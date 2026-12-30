using System;
using ToriStudio.WindowHosting;
using ToriStudio.MemoryRogue.Features.Run.Challenge;

namespace ToriStudio.MemoryRogue.Common.PackageImpl.WindowHosting
{
    /// <summary>
    /// チャレンジの選択（ノーマル / ハード / マスター / エンドレス）。
    /// </summary>
    public sealed class ChallengeSelectInitData : WindowInitData<EmptyShowData>, ICatalogWindowData
    {
        public WindowId Id => WindowId.ChallengeSelect;

        public ChallengeCatalog Catalog { get; }

        public WindowHandler<ConfirmShowData> Confirm { get; }

        public Action<ChallengeCatalog.Entry> OnChallengeChosen { get; }

        public Func<ChallengeType, bool> IsCleared { get; }

        // まだ遊んでいなければ 0
        public Func<ChallengeType, int> GetBestLayer { get; }

        public ChallengeSelectInitData(
            ChallengeCatalog catalog,
            WindowHandler<ConfirmShowData> confirm,
            Action<ChallengeCatalog.Entry> onChallengeChosen,
            Func<ChallengeType, bool> isCleared,
            Func<ChallengeType, int> getBestLayer)
        {
            Catalog = catalog;
            Confirm = confirm;
            OnChallengeChosen = onChallengeChosen;
            IsCleared = isCleared;
            GetBestLayer = getBestLayer;
        }
    }
}
