namespace ToriStudio.MemoryRogue.Features.Run.Campaign
{
    /// <summary>
    /// キャンペーンの成績のランク。下から順に並べてあるので、大小で比べられる（rank >= CampaignRank.S など）。
    /// </summary>
    public enum CampaignRank
    {
        E,
        D,
        C,
        B,
        A,
        S,
        SS,
        SSS,
    }
}
