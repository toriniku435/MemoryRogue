using UnityEngine;
using ToriStudio.WindowHosting;
using ToriStudio.MemoryRogue.Common.PackageImpl.WindowHosting;
using ToriStudio.MemoryRogue.Window.BattlePile.Presenters;
using ToriStudio.MemoryRogue.Window.BattlePile.Views;

namespace ToriStudio.MemoryRogue.Window.BattlePile.Initializer
{
    /// <summary>
    /// 捨て札・パージの中身の一覧（BattlePileWindow.prefab）のコンポジションルート。Presenter を作るだけ。
    /// </summary>
    public sealed class BattlePileWindowInitializer : WindowInitializerBase<BattlePileInitData, BattlePileWindowPresenter>
    {
        [SerializeField] private BattlePileWindowView _view;

        protected override BattlePileWindowPresenter Initialize(BattlePileInitData data)
        {
            return new BattlePileWindowPresenter(_view);
        }
    }
}
