using System;
using ToriStudio.WindowHosting;
using ToriStudio.MemoryRogue.Features.Run.Campaign;

namespace ToriStudio.MemoryRogue.Common.PackageImpl.WindowHosting
{
    /// <summary>
    /// ストーリーのエピソード選択。
    /// </summary>
    public sealed class EpisodeSelectInitData : WindowInitData<EmptyShowData>, ICatalogWindowData
    {
        public WindowId Id => WindowId.EpisodeSelect;

        public WindowHandler<ConfirmShowData> Confirm { get; }

        // 0始まり。開くたびに聞き直す
        public Func<int, bool> IsUnlocked { get; }

        // 条件が無ければ -1
        public Func<int, int> GetRequiredEpisode { get; }

        // 0始まり
        public Action<int> OnEpisodeChosen { get; }

        // クリアしていなければ null
        public Func<int, CampaignRank?> GetBestRank { get; }

        public EpisodeSelectInitData(
            WindowHandler<ConfirmShowData> confirm,
            Func<int, bool> isUnlocked,
            Func<int, int> getRequiredEpisode,
            Action<int> onEpisodeChosen,
            Func<int, CampaignRank?> getBestRank)
        {
            Confirm = confirm;
            IsUnlocked = isUnlocked;
            GetRequiredEpisode = getRequiredEpisode;
            OnEpisodeChosen = onEpisodeChosen;
            GetBestRank = getBestRank;
        }
    }
}
