using UnityEngine;
using ToriStudio.WindowHosting;
using ToriStudio.MemoryRogue.Common.PackageImpl.WindowHosting;
using ToriStudio.MemoryRogue.Features.CardPacks;
using ToriStudio.MemoryRogue.Window.FirstBuild.Presenters;

namespace ToriStudio.MemoryRogue.Window.FirstBuild.Initializer
{
    /// <summary>
    /// ファーストビルドの開封（PackOpeningWindow.prefab）のコンポジションルート。Presenter を作るだけ。
    /// </summary>
    public sealed class FirstBuildWindowInitializer : WindowInitializerBase<FirstBuildInitData, FirstBuildPresenter>
    {
        [SerializeField] private PackOpeningWindowView _view;

        protected override FirstBuildPresenter Initialize(FirstBuildInitData data)
        {
            return new FirstBuildPresenter(_view);
        }
    }
}
