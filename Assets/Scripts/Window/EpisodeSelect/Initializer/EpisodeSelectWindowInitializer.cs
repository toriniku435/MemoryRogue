using UnityEngine;
using ToriStudio.WindowHosting;
using ToriStudio.MemoryRogue.Common.PackageImpl.WindowHosting;
using ToriStudio.MemoryRogue.Window.EpisodeSelect.Presenters;
using ToriStudio.MemoryRogue.Window.EpisodeSelect.Views;

namespace ToriStudio.MemoryRogue.Window.EpisodeSelect.Initializer
{
    /// <summary>
    /// ストーリーのエピソード選択（EpisodeSelectWindow.prefab）のコンポジションルート。Presenter を作るだけ。
    /// </summary>
    public sealed class EpisodeSelectWindowInitializer : WindowInitializerBase<EpisodeSelectInitData, EpisodeSelectPresenter>
    {
        [SerializeField] private EpisodeSelectWindowView _view;

        protected override EpisodeSelectPresenter Initialize(EpisodeSelectInitData data)
        {
            return new EpisodeSelectPresenter(
                _view,
                data.Confirm,
                data.IsUnlocked,
                data.GetRequiredEpisode,
                data.OnEpisodeChosen,
                data.GetBestRank);
        }
    }
}
