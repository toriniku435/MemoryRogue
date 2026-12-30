using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using R3;
using UnityEngine;
using ToriStudio.MemoryRogue.Features.Battle;
using ToriStudio.MemoryRogue.Features.Cards;
using ToriStudio.MemoryRogue.Features.Units;

namespace ToriStudio.MemoryRogue.BattleScene.Piles
{
    /// <summary>
    /// カードの置き場（Piles）の窓口。手札・実行待ち・山札などの表示と、プレイヤーの入力の開け閉めを持ち、外が要る操作と知らせだけを中継する。
    /// カードをどう動かすかは戦闘のルール（Features の BattleRules）で、モデルとユースケースは Context で受け取る。表示は BattleCardPilesPresenterRoot。
    /// 表示はほかのモジュールとのやりとりを Connect で受け取ってから作る。
    /// </summary>
    public sealed class BattleCardPilesFacade : IDisposable
    {
        private readonly BattleCardPilesContext _context;
        private readonly BattleCardPilesModel _piles;
        private readonly BattleCardQueueUseCase _queueUseCase;
        private readonly PlayerInputModel _input = new PlayerInputModel();
        private readonly CompositeDisposable _subscriptions = new CompositeDisposable();

        private BattleCardPilesPresenterRoot _display;
        private UniTaskCompletionSource _executeRequested;

        public CardFlightAnchors Anchors { get; }
        public RectTransform PendingCardTransform => _display.PendingCardTransform;

        public BattleCardPilesFacade(BattleCardPilesContext context)
        {
            _context = context;
            _piles = context.Piles;
            _queueUseCase = context.QueueUseCase;
            Anchors = CardFlightAnchors.From(context.Views.Piles, context.Views.Hand, context.Views.ExecutionQueue);
        }

        public void Connect(BattleCardPilesConnections connections)
        {
            _display = new BattleCardPilesPresenterRoot(_context, connections, _input, Anchors);

            // ユースケースはこの窓口と同じだけ生きるので、外さない
            _context.ExecuteUseCase.OnCardDisposed += connections.Listeners.OnCardDisposed;
            var queue = _piles.ExecutionQueue;
            queue.Queued.Subscribe(_ => connections.Listeners.OnCardQueued.Invoke()).AddTo(_subscriptions);
            queue.ExecuteRequested.Subscribe(_ => _executeRequested?.TrySetResult()).AddTo(_subscriptions);
        }

        public void Initialize() => _display.Initialize();

        public void Dispose()
        {
            _executeRequested?.TrySetCanceled();
            _subscriptions.Dispose();
            _display?.Dispose();
        }

        // 積めるのは開いてから閉じるまで。開け閉めは司令塔が決める
        public void OpenPlayerInput() => _input.Open();

        // 選びかけのパージも閉じる。手札の表示は、閉じた知らせで浮かせた札を下ろす
        public void ClosePlayerInput()
        {
            _queueUseCase.CancelPurgeChoice();
            _input.Close();
        }

        // 実行ボタン（パージの決定ではない）が押されるまで待つ
        public async UniTask WaitExecuteRequestedAsync(CancellationToken ct)
        {
            var source = new UniTaskCompletionSource();
            _executeRequested = source;
            try
            {
                using (ct.Register(() => source.TrySetCanceled(ct)))
                {
                    await source.Task;
                }
            }
            finally
            {
                _executeRequested = null;
            }
        }

        // 対象は司令塔が Units に聞いて決めたもの。パージするカードなら、手札の選択に入る
        public bool Queue(CardData card, int handIndex, UnitStatusModel target)
        {
            return _queueUseCase.Queue(card, handIndex, target);
        }

        public void OnTargetPickerPointerChanged(bool isOver) => _display.OnTargetPickerPointerChanged(isOver);

        // 左から最初の1枚。無ければ null（チュートリアルが指す）
        public RectTransform FindCardTransform(string cardId) => _display.FindCardTransform(cardId);
    }
}
