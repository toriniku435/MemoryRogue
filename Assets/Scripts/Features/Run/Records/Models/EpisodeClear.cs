using System;
using ToriStudio.MemoryRogue.Features.Run.Campaign;

namespace ToriStudio.MemoryRogue.Features.Run.Records
{
    /// <summary>
    /// ストーリーのエピソードを1回クリアした記録。同じエピソードを何度クリアしても1件ずつ残る。
    /// </summary>
    public sealed class EpisodeClear
    {
        public DateTime ClearedAt { get; }

        // 0始まり
        public int EpisodeIndex { get; }

        public int Score { get; }

        // 記録から読めなかったときは null（クリアしたことは変わらない）
        public CampaignRank? Rank { get; }

        // 記録から読めなかったときは null
        public EndingRoute? Route { get; }

        public int RemainingTokens { get; }

        public int BackupBoostCount { get; }

        public EpisodeClear(
            DateTime clearedAt,
            int episodeIndex,
            int score,
            CampaignRank? rank,
            EndingRoute? route,
            int remainingTokens,
            int backupBoostCount)
        {
            ClearedAt = clearedAt;
            EpisodeIndex = episodeIndex;
            Score = score;
            Rank = rank;
            Route = route;
            RemainingTokens = remainingTokens;
            BackupBoostCount = backupBoostCount;
        }
    }
}
