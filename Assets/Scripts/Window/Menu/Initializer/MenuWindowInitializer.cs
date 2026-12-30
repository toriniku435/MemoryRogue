using UnityEngine;
using ToriStudio.WindowHosting;
using ToriStudio.MemoryRogue.Common.PackageImpl.WindowHosting;
using ToriStudio.MemoryRogue.Window.Menu.Presenters;
using ToriStudio.MemoryRogue.Window.Menu.Views;

namespace ToriStudio.MemoryRogue.Window.Menu.Initializer
{
    /// <summary>
    /// ボタンを縦に並べるだけのウインドウ（MenuWindow.prefab）のコンポジションルート。Presenter を作るだけ。
    /// </summary>
    public sealed class MenuWindowInitializer : WindowInitializerBase<MenuWindowInitData, MenuWindowPresenter>
    {
        [SerializeField] private MenuWindowView _view;

        protected override MenuWindowPresenter Initialize(MenuWindowInitData data)
        {
            return new MenuWindowPresenter(_view, data);
        }
    }
}
