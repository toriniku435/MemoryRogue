using System;
using ToriStudio.WindowHosting;

namespace ToriStudio.MemoryRogue.Common.PackageImpl.WindowHosting
{
    /// <summary>
    /// オプション（タイトル・マップ・バトルで共通）。
    /// </summary>
    public sealed class GameOptionsInitData : WindowInitData<EmptyShowData>, ICatalogWindowData
    {
        public WindowId Id => WindowId.GameOptions;

        public WindowHandler<ConfirmShowData> Confirm { get; }

        // null なら削除の行を出さない（タイトルだけが渡す）
        public Action OnDeleteUserData { get; }

        public GameOptionsInitData(WindowHandler<ConfirmShowData> confirm, Action onDeleteUserData = null)
        {
            Confirm = confirm;
            OnDeleteUserData = onDeleteUserData;
        }
    }
}
