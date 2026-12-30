using UnityEngine;
using ToriStudio.WindowHosting;
using ToriStudio.MemoryRogue.Common.PackageImpl.WindowHosting;
using ToriStudio.MemoryRogue.Window.Reward.Presenters;
using ToriStudio.MemoryRogue.Window.Reward.Views;

namespace ToriStudio.MemoryRogue.Window.Reward.Initializer
{
    /// <summary>
    /// ステージの報酬（StageRewardWindow.prefab）のコンポジションルート。Presenter を作るだけ。
    /// </summary>
    public sealed class StageRewardWindowInitializer : WindowInitializerBase<StageRewardInitData, StageRewardPresenter>
    {
        [SerializeField] private StageRewardView _view;

        protected override StageRewardPresenter Initialize(StageRewardInitData data)
        {
            return new StageRewardPresenter(_view);
        }
    }
}
