namespace ToriStudio.MemoryRogue.Features.Run.Campaign
{
    /// <summary>
    /// ランクで分かれるエンディング。どのランクがどのルートかは CampaignResultCalculator.RouteOf が決める。
    /// </summary>
    public enum EndingRoute
    {
        Bad,
        Normal,
        Best,
    }
}
