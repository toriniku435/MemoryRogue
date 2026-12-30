using UnityEngine;
using ToriStudio.WindowHosting;
using ToriStudio.MemoryRogue.Common.PackageImpl.WindowHosting;
using ToriStudio.MemoryRogue.Window.UnitUpgrade.Presenters;
using ToriStudio.MemoryRogue.Window.UnitUpgrade.Views;

namespace ToriStudio.MemoryRogue.Window.UnitUpgrade.Initializer
{
    /// <summary>
    /// ユニット強化（UnitUpgradeWindow.prefab）のコンポジションルート。Presenter を作るだけ。
    /// </summary>
    public sealed class UnitUpgradeWindowInitializer : WindowInitializerBase<UnitUpgradeInitData, UnitUpgradePresenter>
    {
        [SerializeField] private UnitUpgradeWindowView _view;

        protected override UnitUpgradePresenter Initialize(UnitUpgradeInitData data)
        {
            return new UnitUpgradePresenter(_view, data);
        }
    }
}
