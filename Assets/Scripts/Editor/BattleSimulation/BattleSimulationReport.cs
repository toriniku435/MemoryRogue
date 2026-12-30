using System.Collections.Generic;
using System.Linq;

namespace ToriStudio.MemoryRogue.Editor.BattleSimulation
{
    /// <summary>
    /// 何戦分かの結果をまとめた数字（勝率とそのぶれ幅、平均ターン数、勝ったときの残りHP、終わり方の内訳、決着したターンの分布）。
    /// </summary>
    public sealed class BattleSimulationReport
    {
        private readonly IReadOnlyList<BattleSimulationResult> _results;
        private readonly WilsonInterval _winRate;

        public int Count => _results.Count;
        public float WinRate => _winRate.Rate;

        // 試行回数から見た、本当の勝率がありそうな範囲（WilsonInterval）
        public float WinRateLow => _winRate.Low;
        public float WinRateHigh => _winRate.High;

        public float AverageTurnCount => Count == 0 ? 0f : (float)_results.Average(result => result.TurnCount);

        // 1度も勝っていなければ 0
        public float AverageRemainingHpOnVictory { get; }

        public BattleTurnDistribution Turns { get; }

        public BattleSimulationReport(IEnumerable<BattleSimulationResult> results)
        {
            _results = results.ToList();
            _winRate = new WilsonInterval(CountOf(BattleSimulationOutcome.Victory), Count);
            Turns = new BattleTurnDistribution(_results);
            var victories = _results.Where(result => result.Outcome == BattleSimulationOutcome.Victory).ToList();
            AverageRemainingHpOnVictory = victories.Count == 0 ? 0f : (float)victories.Average(result => result.RemainingHp);
        }

        public int CountOf(BattleSimulationOutcome outcome) => _results.Count(result => result.Outcome == outcome);

        public float RateOf(BattleSimulationOutcome outcome) => Count == 0 ? 0f : CountOf(outcome) / (float)Count;
    }
}
