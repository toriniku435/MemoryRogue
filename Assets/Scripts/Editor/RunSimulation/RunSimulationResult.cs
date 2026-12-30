using System.Collections.Generic;
using ToriStudio.MemoryRogue.Features.Run.Campaign;

namespace ToriStudio.MemoryRogue.Editor.RunSimulation
{
    /// <summary>
    /// ストーリーを1回通して遊んだ結果。
    /// </summary>
    public sealed class RunSimulationResult
    {
        public int Seed { get; }
        public bool IsCleared { get; }

        // たどり着いたステージごとの、負けた回数。途中で終わったら、最後の要素が諦めたステージ
        public IReadOnlyList<int> DefeatCounts { get; }

        public int MaxHp { get; }
        public int MaxMemory { get; }

        // 途中で終わったときも、そこまでの分で計算する
        public CampaignResult Score { get; }

        public RunSimulationResult(
            int seed,
            bool isCleared,
            IReadOnlyList<int> defeatCounts,
            int maxHp,
            int maxMemory,
            CampaignResult score)
        {
            Seed = seed;
            IsCleared = isCleared;
            DefeatCounts = defeatCounts;
            MaxHp = maxHp;
            MaxMemory = maxMemory;
            Score = score;
        }
    }
}
