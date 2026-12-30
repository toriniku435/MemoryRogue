using System.Collections.Generic;
using System.Linq;

namespace ToriStudio.MemoryRogue.Editor.BattleSimulation
{
    /// <summary>
    /// 何ターン目に決着したかの分布。勝ちと負け（カード切れも含む）を分けて、ターンの区間ごとに数える。
    /// 上限のターンで打ち切った戦闘は決着していないので、分布に入れず数だけ持つ。描き方は知らない。
    /// </summary>
    public sealed class BattleTurnDistribution
    {
        /// <summary>
        /// 分布の1本分。FirstTurn から LastTurn までに決着した数。
        /// </summary>
        public readonly struct Bin
        {
            public int FirstTurn { get; }
            public int LastTurn { get; }
            public int VictoryCount { get; }
            public int LossCount { get; }

            public int Count => VictoryCount + LossCount;

            public Bin(int firstTurn, int lastTurn, int victoryCount, int lossCount)
            {
                FirstTurn = firstTurn;
                LastTurn = lastTurn;
                VictoryCount = victoryCount;
                LossCount = lossCount;
            }
        }

        // 長引く戦闘があっても棒が細くなりすぎないよう、超えるなら1本に入れるターンを増やす
        private const int MaxBinCount = 25;
        private static readonly int[] BinWidths = { 1, 2, 5, 10 };

        // ターンの早い順。間の0戦の区間も含む
        public IReadOnlyList<Bin> Bins { get; }
        public int TimedOutCount { get; }

        // 1戦も無ければ null
        public int? VictoryMedian { get; }
        public int? LossMedian { get; }

        public BattleTurnDistribution(IReadOnlyList<BattleSimulationResult> results)
        {
            var victories = new List<int>();
            var losses = new List<int>();
            foreach (var result in results)
            {
                if (result.Outcome == BattleSimulationOutcome.TimedOut)
                {
                    TimedOutCount++;
                    continue;
                }
                (result.Outcome == BattleSimulationOutcome.Victory ? victories : losses).Add(result.TurnCount);
            }
            VictoryMedian = MedianOf(victories);
            LossMedian = MedianOf(losses);
            Bins = CreateBins(victories, losses);
        }

        private IReadOnlyList<Bin> CreateBins(List<int> victories, List<int> losses)
        {
            var bins = new List<Bin>();
            var all = victories.Concat(losses).ToList();
            if (all.Count == 0) return bins;

            int min = all.Min();
            int max = all.Max();
            int width = BinWidths.FirstOrDefault(candidate => IndexOf(max, candidate) - IndexOf(min, candidate) < MaxBinCount);
            if (width == 0)
            {
                width = BinWidths[BinWidths.Length - 1];
            }
            for (int index = IndexOf(min, width); index <= IndexOf(max, width); index++)
            {
                int current = index;
                bins.Add(new Bin(
                    index * width + 1,
                    (index + 1) * width,
                    victories.Count(turn => IndexOf(turn, width) == current),
                    losses.Count(turn => IndexOf(turn, width) == current)));
            }
            return bins;
        }

        // ターンは1から数える
        private int IndexOf(int turn, int width) => (turn - 1) / width;

        // 偶数なら、真ん中2つの早い方
        private int? MedianOf(List<int> turns)
        {
            if (turns.Count == 0) return null;
            turns.Sort();
            return turns[(turns.Count - 1) / 2];
        }
    }
}
