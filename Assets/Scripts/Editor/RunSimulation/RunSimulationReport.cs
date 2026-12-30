using System;
using System.Collections.Generic;
using System.Linq;
using ToriStudio.MemoryRogue.Features.Run.Campaign;
using ToriStudio.MemoryRogue.Editor.BattleSimulation;

namespace ToriStudio.MemoryRogue.Editor.RunSimulation
{
    /// <summary>
    /// 何回分かのストーリーの結果をまとめた数字（踏破率、敗北の回数、ステージごとの難しさ、ランクの内訳）。
    /// </summary>
    public sealed class RunSimulationReport
    {
        /// <summary>
        /// 1ステージ分。率の分母は ReachRate が全体、ほかはそのステージに着いたランだけ。
        /// </summary>
        public readonly struct Stage
        {
            public float ReachRate { get; }
            public float FirstTryWinRate { get; }
            public float AverageDefeatCount { get; }
            // ここで諦めた割合
            public float GiveUpRate { get; }

            public Stage(float reachRate, float firstTryWinRate, float averageDefeatCount, float giveUpRate)
            {
                ReachRate = reachRate;
                FirstTryWinRate = firstTryWinRate;
                AverageDefeatCount = averageDefeatCount;
                GiveUpRate = giveUpRate;
            }
        }

        private readonly IReadOnlyList<RunSimulationResult> _results;
        private readonly IReadOnlyList<RunSimulationResult> _cleared;

        public int Count => _results.Count;
        public WilsonInterval ClearRate { get; }
        public float FlawlessClearRate => Rate(_cleared.Count(result => result.Score.BackupBoostCount == 0));
        public float AverageBackupBoostCount => Average(_results, result => result.Score.BackupBoostCount);

        // 踏破したランの平均。1回も無ければ 0
        public float AverageRemainingTokens => Average(_cleared, result => result.Score.RemainingTokens);
        public float AverageMaxHp => Average(_cleared, result => result.MaxHp);
        public float AverageMaxMemory => Average(_cleared, result => result.MaxMemory);

        public IReadOnlyList<Stage> Stages { get; }

        public RunSimulationReport(IReadOnlyList<RunSimulationResult> results, int stageCount)
        {
            _results = results;
            _cleared = results.Where(result => result.IsCleared).ToList();
            ClearRate = new WilsonInterval(_cleared.Count, results.Count);
            Stages = Enumerable.Range(0, stageCount).Select(CreateStage).ToList();
        }

        // 分母は全部のラン（踏破しなければランクは付かない）
        public float RankRate(CampaignRank rank) => Rate(_cleared.Count(result => result.Score.Rank == rank));

        private Stage CreateStage(int index)
        {
            var reached = _results.Where(result => result.DefeatCounts.Count > index).ToList();
            if (reached.Count == 0) return default;

            float count = reached.Count;
            return new Stage(
                Rate(reached.Count),
                reached.Count(result => result.DefeatCounts[index] == 0) / count,
                (float)reached.Average(result => result.DefeatCounts[index]),
                reached.Count(result => !result.IsCleared && result.DefeatCounts.Count == index + 1) / count);
        }

        private float Rate(int count) => Count == 0 ? 0f : count / (float)Count;

        private float Average(IReadOnlyList<RunSimulationResult> results, Func<RunSimulationResult, float> select)
        {
            return results.Count == 0 ? 0f : results.Average(select);
        }
    }
}
