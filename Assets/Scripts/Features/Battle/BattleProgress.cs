using System;
using System.Collections.Generic;
using ToriStudio.MemoryRogue.Features.Cards;
using ToriStudio.MemoryRogue.Features.Statuses;
using ToriStudio.MemoryRogue.Features.Units;

namespace ToriStudio.MemoryRogue.Features.Battle
{
    /// <summary>
    /// 戦闘の進め方の決まり: ターンの中で何がどの順に起き、いつ決着するか。待たずに1手ずつ進み、間合いと見せ方は回す側が持つ。
    /// 1ターンは StartPlayerTurn → （カードを積む）→ HasNextCard の間 ExecuteNextCard → EndPlayerTurn → EnemyTurn。IsOver になるまで繰り返す。
    /// </summary>
    public sealed class BattleProgress
    {
        private readonly BattleRules _rules;
        private readonly QueuedCardRunner _cardRunner;

        public int TurnNumber { get; private set; }

        public bool IsPlayerDefeated => _rules.Player.CurrentHp == 0;

        // カードがすべてパージされて負けが決まったか
        public bool IsDeckExhausted { get; private set; }

        // プレイヤーが倒れた・敵が全滅した・カードがすべてパージされた、のどれかで決着
        public bool IsOver => IsPlayerDefeated || _rules.Enemies.AreAllDefeated || IsDeckExhausted;

        // 相打ちは負け
        public bool IsVictory => IsOver && !IsPlayerDefeated && !IsDeckExhausted;

        // 1体だけ倒れた場合は、残りの敵へ対象が移るので続ける
        public bool HasNextCard =>
            _rules.Piles.ExecutionQueue.Count > 0 && !_rules.Enemies.AreAllDefeated && !IsDeckExhausted;

        // 負けても返らない
        public int TokensSpent => _rules.Tokens.Spent;

        // マイニングの上乗せ（%）の合計。勝ったときだけ効くかは受け取る側が決める
        public int TokenBonusPercent
        {
            get
            {
                int total = 0;
                foreach (var effect in _rules.Player.StatusEffects)
                {
                    if (effect.Id == TokenBonusStatusEffect.EffectId)
                    {
                        total += effect.Value;
                    }
                }
                return total;
            }
        }

        // 何ターン目か。開始時の効果より前に飛ぶ
        public event Action<int> OnPlayerTurnStarting;

        // 使い手・カード・対象。敵味方どちらのカードでも、効果を当てる前に飛ぶ
        public event Action<UnitStatusModel, CardData, UnitStatusModel> OnCardExecuting;

        // 効果を当て終えた。この後の HP の変化（継続効果など）は、そのカードのせいではない
        public event Action OnCardExecuted;

        // 1回だけ飛ぶ
        public event Action OnDeckExhausted;

        public BattleProgress(BattleRules rules)
        {
            _rules = rules;
            _cardRunner = new QueuedCardRunner(rules.Player, rules.ExecuteUseCase, rules.Targets, rules.EffectUseCase);
            _cardRunner.OnCardExecuting += TellCardExecuting;
            rules.EffectUseCase.OnEnemyCardExecuting += TellCardExecuting;
        }

        public void StartPlayerTurn()
        {
            TurnNumber++;
            OnPlayerTurnStarting?.Invoke(TurnNumber);

            _rules.Player.ResolveTurnStartEffects();
            // プレイヤーが参考にするため、敵の次の行動を先に決める
            _rules.Enemies.PlanActions(TurnNumber, _rules.Random);
            _rules.DrawUseCase.Draw();
        }

        public void ExecuteNextCard()
        {
            if (!_cardRunner.ExecuteNext()) return;

            OnCardExecuted?.Invoke();
            CheckDeckExhausted();
        }

        public void EndPlayerTurn()
        {
            _rules.TurnEndUseCase.DiscardHandAndQueue();
            // ターンの終わりにメモリーを満タンに戻す
            _rules.Player.RestoreStamina();
            _rules.Player.ResolveTurnEndEffects();
        }

        // 生きている敵を前から順に、プレイヤーの番の初めに決めた予定どおり動かす。
        // 列挙を進めるたびに1つ起きる（返した段は、次に進めたときに起きる）。最後まで回すこと
        public IEnumerable<EnemyTurnStep> EnemyTurn()
        {
            bool isFirst = true;
            foreach (var enemy in _rules.Enemies.Statuses)
            {
                if (enemy.CurrentHp == 0) continue;

                if (!isFirst) yield return EnemyTurnStep.NextEnemy;
                isFirst = false;

                enemy.ResolveTurnStartEffects();
                foreach (var action in _rules.EnemyActionUseCase.RollTurnActions(enemy))
                {
                    yield return EnemyTurnStep.Action;
                    _rules.EnemyActionUseCase.Execute(action, enemy);
                    OnCardExecuted?.Invoke();

                    // 決着したら、番の終わりの効果を解決する意味も無い
                    if (IsPlayerDefeated) yield break;
                }

                // 状態効果が無ければ起きることも無いので段は返さないが、解決は飛ばさない（番の終わりの知らせで予定を消し、独りの番を数える）
                if (enemy.StatusEffects.Count > 0) yield return EnemyTurnStep.TurnEndEffects;
                enemy.ResolveTurnEndEffects();
                if (IsPlayerDefeated) yield break;
            }
        }

        // 最後の1個で全滅させていれば勝ちなので、尽きたことにはしない
        private void CheckDeckExhausted()
        {
            if (IsDeckExhausted || _rules.Enemies.AreAllDefeated || !_rules.Piles.IsExhausted) return;
            IsDeckExhausted = true;
            OnDeckExhausted?.Invoke();
        }

        private void TellCardExecuting(UnitStatusModel user, CardData card, UnitStatusModel target)
        {
            OnCardExecuting?.Invoke(user, card, target);
        }
    }
}
