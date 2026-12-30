using System;
using System.Collections.Generic;
using ToriStudio.MemoryRogue.Features.Battle;

namespace ToriStudio.MemoryRogue.Editor.BattleSimulation
{
    /// <summary>
    /// 条件どおりに戦闘を画面なしで繰り返す。戦闘の決まりは本編と同じ BattleProgress で、カードの選び方だけを IBattleAutoPlayer に任せる。
    /// ウインドウからも、コマンドライン（run_script）からも、ここを呼ぶ。
    /// </summary>
    public sealed class BattleSimulationRunner
    {
        // ブロックや回復が勝つと終わらない組み合わせがあるので、ここで打ち切る
        private const int MaxTurnCount = 100;

        private readonly IBattleAutoPlayer _autoPlayer;

        // 1戦ごとに、始まる前に飛ぶ。戦闘の中身を数える側（BattleCardStats）が見張りを始める
        public event Action<BattleRules, BattleProgress> OnBattleStarting;

        public BattleSimulationRunner(IBattleAutoPlayer autoPlayer)
        {
            _autoPlayer = autoPlayer;
        }

        // 列挙を進めるたびに1戦する（進み具合を見せる・途中でやめるのは呼ぶ側）
        public IEnumerable<BattleSimulationResult> Run(BattleSimulationCondition condition)
        {
            for (int i = 0; i < condition.TrialCount; i++)
            {
                yield return RunOne(condition, unchecked(condition.BaseSeed + i));
            }
        }

        public BattleSimulationResult RunOne(BattleSimulationCondition condition, int seed)
        {
            var rules = new BattleRules(condition.CreateSetup(seed));
            var progress = new BattleProgress(rules);
            OnBattleStarting?.Invoke(rules, progress);
            while (!progress.IsOver && progress.TurnNumber < MaxTurnCount)
            {
                PlayPlayerTurn(rules, progress);
                if (progress.IsOver) break;

                // 進めるだけで敵の番が起きる。間を置く相手がいないので、段は見ない
                foreach (var _ in progress.EnemyTurn()) { }
            }
            return new BattleSimulationResult(
                seed,
                OutcomeOf(progress),
                progress.TurnNumber,
                rules.Player.CurrentHp,
                progress.TokenBonusPercent,
                progress.TokensSpent);
        }

        private void PlayPlayerTurn(BattleRules rules, BattleProgress progress)
        {
            progress.StartPlayerTurn();
            _autoPlayer.QueueCards(rules);
            while (progress.HasNextCard)
            {
                progress.ExecuteNextCard();
            }
            progress.EndPlayerTurn();
        }

        private BattleSimulationOutcome OutcomeOf(BattleProgress progress)
        {
            if (!progress.IsOver) return BattleSimulationOutcome.TimedOut;
            if (progress.IsVictory) return BattleSimulationOutcome.Victory;
            return progress.IsPlayerDefeated ? BattleSimulationOutcome.Defeat : BattleSimulationOutcome.DeckExhausted;
        }
    }
}
