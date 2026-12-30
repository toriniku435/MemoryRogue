using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using ToriStudio.MemoryRogue.Common.Interaction;
using ToriStudio.MemoryRogue.Common.PackageImpl.LocalData;
using ToriStudio.MemoryRogue.Features.Battle;
using ToriStudio.MemoryRogue.Features.Cards;
using ToriStudio.MemoryRogue.Features.Units;
using ToriStudio.MemoryRogue.BattleScene.Match;
using ToriStudio.MemoryRogue.BattleScene.Monitor;
using ToriStudio.MemoryRogue.BattleScene.Piles;
using ToriStudio.MemoryRogue.BattleScene.Shared;
using ToriStudio.MemoryRogue.BattleScene.Units;
using ToriStudio.MemoryRogue.BattleScene.Windows;

namespace ToriStudio.MemoryRogue.BattleScene.Scope
{
    /// <summary>
    /// 戦闘の司令塔: 戦闘を始め（窓口をつなぐのは BattleModuleConnector）、戦闘の決まり（BattleProgress）を間を置きながら進め、その知らせをモジュールに伝える。
    /// 持つのは待ち（BattlePacer）と見せ方の順番だけで、何がどの順に起きて、いつ決着するかは BattleProgress。カードの向け先は BattleTargetingFlow。
    /// 段階が変わるときにすること（積める間の開け閉め、実況ログの開け閉めなど）は、モジュールに段階を見させず、ここでその場で命じる。
    /// 同じ時点で複数に知らせるときは、ここに書いた順に届く（ログが先、など）。
    /// 特別な戦闘（練習の戦闘など）は継承して節目のフック（On…、ここでは何もしない）を上書きする。進め方そのものは子に開かない。
    /// </summary>
    public class BattleFlow : IBattleFlow
    {
        private readonly BattleProgress _progress;
        private readonly BattleMatchFacade _match;
        private readonly BattleUnitsFacade _units;
        private readonly BattleCardPilesFacade _piles;
        private readonly BattleMonitorFacade _monitor;
        private readonly BattleWindowsFacade _windows;
        private readonly BattleTargetingFlow _targeting;
        private readonly BattleLogRecorder _logRecorder;
        private readonly BattleModuleConnector _connector;
        private readonly InputLock _inputLock;
        private readonly CardPreviewModel _preview;
        private readonly CurrentActionModel _currentAction;
        private readonly bool _isTouch;
        private readonly BattlePacer _pacer;

        private IDisposable _inputLockHandle;

        public BattleFlow(BattleFlowContext context)
        {
            _progress = context.Progress;
            _match = context.Match;
            _units = context.Units;
            _piles = context.Piles;
            _monitor = context.Monitor;
            _windows = context.Windows;
            _targeting = context.Targeting;
            _logRecorder = context.LogRecorder;
            _connector = context.Connector;
            _inputLock = context.InputLock;
            _preview = context.Preview;
            _currentAction = context.CurrentAction;
            _isTouch = context.InteractionMode == InteractionMode.Touch;
            _pacer = new BattlePacer(() => context.LocalData.Settings().BattleSpeed);
        }

        // 戦闘の支度がすべて済んだ（手札も作られた）とき
        protected virtual void OnInitialized() { }

        // 引き終えて、プレイヤーが操作できるようになったとき
        protected virtual void OnPlayerInputReady() { }

        // 実行待ちにカードが積まれたとき（戻した・実行したときは来ない）
        protected virtual void OnCardQueued() { }

        // 実行ボタンが押された瞬間（入力を閉じる前）
        protected virtual void OnExecuteRequested() { }

        // 敵の番が始まったとき（ログの見出しの後）
        protected virtual void OnEnemyTurnStarted() { }

        protected virtual void OnDispose() { }

        // 戦闘を始める順番。つなぐのが先（窓口は Connect で中を作る）。手札は候補一覧と OnInitialized より先（それらが手札の位置を聞く）。
        // ユニットは動く見た目を読んでから表示する
        public async UniTask InitializeAsync(CancellationToken token)
        {
            _connector.Connect(onCardQueued: OnCardQueued);
            ListenToProgress();
            // ユニットの今の値を覚えてから見張るので、戦闘が動き出す前に
            _logRecorder.Initialize();
            _monitor.Initialize();
            _piles.Initialize();
            await _units.LoadVisualsAsync(token);
            _units.InitializeDisplay();
            await _windows.CreateWindowsAsync(token);
            _windows.Initialize();
            OnInitialized();
        }

        public async UniTaskVoid StartAsync(CancellationToken ct)
        {
            bool aborted = await _match.RunAbortableAsync(RunTurnsAsync, ct);
            if (aborted)
            {
                // ターンの途中で打ち切られても、手札を使えないまま決着へ進む
                ClosePlayerInput();
                _monitor.OpenLiveLog();
            }

            // 決着の後は何を押しても結果は変わらないので、シーンを出るまで画面ごと触れなくする
            _inputLockHandle = _inputLock.Lock();
            var result = _match.Decide(
                isVictory: _progress.IsVictory,
                isDeckExhausted: _progress.IsDeckExhausted,
                tokenBonusPercent: _progress.TokenBonusPercent,
                tokensSpent: _progress.TokensSpent);
            // 結果のトーストを読めるだけ置いてから戻る
            await _pacer.WaitAsync(BattlePause.BattleEnd, ct);
            _match.Leave(result);
        }

        public void Dispose()
        {
            OnDispose();
            _inputLockHandle?.Dispose();
        }

        private async UniTask RunTurnsAsync(CancellationToken ct)
        {
            while (!_progress.IsOver)
            {
                // プレイヤーターン
                await PlayerTurnAsync(ct);
                if (_progress.IsOver) break;

                // ターン切り替えのワンクッション
                await _pacer.WaitAsync(BattlePause.TurnSwitch, ct);

                // 敵ターン
                await EnemyTurnAsync(ct);
            }
        }

        private async UniTask PlayerTurnAsync(CancellationToken ct)
        {
            // 開始時の効果、敵の予定、手札の補充
            _progress.StartPlayerTurn();

            // ユーザー入力を有効にする
            _piles.OpenPlayerInput();
            OnPlayerInputReady();

            // 実行ボタン押下待機
            await _piles.WaitExecuteRequestedAsync(ct);

            // 押された瞬間に知らせる（実行中に「実行を押して」のような案内を残さない）
            OnExecuteRequested();

            // 入力を閉じてからログ開く（実行中のクリックで、消化中のリストに積ませない）
            ClosePlayerInput();
            _monitor.OpenLiveLog();

            // セットしたカードを実行
            await ExecuteQueuedCardsAsync(ct);

            // 手札の破棄、メモリーの補充、終了時の効果
            _progress.EndPlayerTurn();
        }

        private async UniTask ExecuteQueuedCardsAsync(CancellationToken ct)
        {
            bool hadQueuedCards = _progress.HasNextCard;
            while (_progress.HasNextCard)
            {
                await _pacer.WaitAsync(BattlePause.PlayerCard, ct);

                // カード実行
                _progress.ExecuteNextCard();
            }

            // 最後の1個の結果が見えないまま手札が消えないように。何も積んでいなければ待たない
            if (hadQueuedCards)
            {
                await _pacer.WaitAsync(BattlePause.PlayerTurnEnd, ct);
            }
        }

        private async UniTask EnemyTurnAsync(CancellationToken ct)
        {
            // ログ記録：敵ターン開始
            _logRecorder.RecordEnemyTurn();
            OnEnemyTurnStarted();

            // 1つ起きるごとに、その前に間を置く（継続効果が行動の結果と同じ瞬間に起きないように、など）
            foreach (var step in _progress.EnemyTurn())
            {
                await _pacer.WaitAsync(PauseBefore(step), ct);
            }
        }

        private BattlePause PauseBefore(EnemyTurnStep step)
        {
            switch (step)
            {
                case EnemyTurnStep.NextEnemy: return BattlePause.EnemySwitch;
                case EnemyTurnStep.TurnEndEffects: return BattlePause.EnemyTurnEnd;
                default: return BattlePause.EnemyAction;
            }
        }

        // 対象待ちを先に解く: 手札は「解ける → 閉じる」の順で、浮かせていた札と積んだ札の覚えを片付ける。
        // タッチで開いた説明は別のものをタップするまで残るので、実行の結果が隠れないようここで閉じる
        private void ClosePlayerInput()
        {
            _targeting.CloseChoice();
            _piles.ClosePlayerInput();
            if (_isTouch)
            {
                _preview.Clear();
            }
        }

        // 進行はこの司令塔と同じだけ生きるので、外さない
        private void ListenToProgress()
        {
            _progress.OnPlayerTurnStarting += TellPlayerTurnStarting;
            _progress.OnCardExecuting += TellCardExecuting;
            // 処理中なのは効果を当てている間だけ。この後の HP の変化（継続効果など）にカードの名前を付けない
            _progress.OnCardExecuted += _currentAction.Clear;
            _progress.OnDeckExhausted += _logRecorder.RecordDeckExhausted;
        }

        private void TellPlayerTurnStarting(int turnNumber)
        {
            _logRecorder.RecordPlayerTurn(turnNumber);
            _monitor.CloseLiveLog();
        }

        // ログが見た目より先: 行動の行が結果の数字より先に並ぶように
        private void TellCardExecuting(UnitStatusModel user, CardData card, UnitStatusModel target)
        {
            _logRecorder.RecordCardUsed(user, card, target);
            _currentAction.Set(user, card);
        }
    }
}
