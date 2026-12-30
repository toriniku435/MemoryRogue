using UnityEngine;
using ToriStudio.WindowHosting;
using ToriStudio.MemoryRogue.Common.PackageImpl.WindowHosting;
using ToriStudio.MemoryRogue.Window.ChallengeSelect.Presenters;
using ToriStudio.MemoryRogue.Window.ChallengeSelect.Views;

namespace ToriStudio.MemoryRogue.Window.ChallengeSelect.Initializer
{
    /// <summary>
    /// チャレンジの選択（ChallengeSelectWindow.prefab）のコンポジションルート。Presenter を作るだけ。
    /// </summary>
    public sealed class ChallengeSelectWindowInitializer : WindowInitializerBase<ChallengeSelectInitData, ChallengeSelectPresenter>
    {
        [SerializeField] private ChallengeSelectWindowView _view;

        protected override ChallengeSelectPresenter Initialize(ChallengeSelectInitData data)
        {
            return new ChallengeSelectPresenter(
                _view,
                data.Catalog,
                data.Confirm,
                data.OnChallengeChosen,
                data.IsCleared,
                data.GetBestLayer);
        }
    }
}
