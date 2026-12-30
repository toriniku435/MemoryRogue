namespace ToriStudio.MemoryRogue.Features.Run.Campaign
{
    /// <summary>
    /// キャンペーン1回分の成績。CampaignResultCalculator が組み立て、エンディング → リザルトへそのまま渡る。
    /// 計算を1箇所に閉じ込めるため、読む側は計算しない。
    /// </summary>
    public sealed class CampaignResult
    {
        public int RemainingTokens { get; }

        public int BackupBoostCount { get; }

        public int TokenPoints { get; }

        // 正の数
        public int BackupPenalty { get; }

        // 0未満にはならない
        public int Score { get; }

        public CampaignRank Rank { get; }

        public EndingRoute Route { get; }

        public CampaignResult(
            int remainingTokens,
            int backupBoostCount,
            int tokenPoints,
            int backupPenalty,
            int score,
            CampaignRank rank,
            EndingRoute route)
        {
            RemainingTokens = remainingTokens;
            BackupBoostCount = backupBoostCount;
            TokenPoints = tokenPoints;
            BackupPenalty = backupPenalty;
            Score = score;
            Rank = rank;
            Route = route;
        }
    }
}
