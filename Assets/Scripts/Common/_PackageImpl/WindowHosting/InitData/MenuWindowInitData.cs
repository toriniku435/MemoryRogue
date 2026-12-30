using System.Collections.Generic;
using ToriStudio.WindowHosting;
using ToriStudio.MemoryRogue.Common.Localization;

namespace ToriStudio.MemoryRogue.Common.PackageImpl.WindowHosting
{
    /// <summary>
    /// ボタンを縦に並べるだけのウインドウ（マップ・バトルのメニュー、タイトルのコレクション）。
    /// 中身は、タイトルと上から並べる項目。
    /// </summary>
    public sealed class MenuWindowInitData : WindowInitData<EmptyShowData>, ICatalogWindowData
    {
        public WindowId Id => WindowId.Menu;

        public UiTextKey Title { get; }
        public IReadOnlyList<MenuItemData> Items { get; }

        // 確認のある項目が無ければ null
        public WindowHandler<ConfirmShowData> Confirm { get; }

        public MenuWindowInitData(UiTextKey title, WindowHandler<ConfirmShowData> confirm, params MenuItemData[] items)
        {
            Title = title;
            Confirm = confirm;
            Items = items;
        }
    }
}
