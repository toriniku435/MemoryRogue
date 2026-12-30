using System;
using ToriStudio.MemoryRogue.Common.Localization;

namespace ToriStudio.MemoryRogue.Common.PackageImpl.WindowHosting
{
    /// <summary>
    /// メニューのボタン1つ分。canPress（null なら常に押せる）は開くたびと押したときに確かめ、押せなければボタンを暗くする。
    /// confirm があれば、OK でメニューを閉じてから onClicked を呼ぶ。無ければメニューを開いたまま呼ぶ（オプションなど、上に重ねて開くもの）。
    /// </summary>
    public sealed class MenuItemData
    {
        private readonly Func<bool> _canPress;

        public UiTextKey Label { get; }
        public Action OnClicked { get; }
        public MenuItemStyle Style { get; }
        public MenuConfirmData Confirm { get; }

        public MenuItemData(
            UiTextKey label,
            Action onClicked,
            MenuItemStyle style = MenuItemStyle.Normal,
            Func<bool> canPress = null,
            MenuConfirmData confirm = null)
        {
            Label = label;
            OnClicked = onClicked;
            Style = style;
            _canPress = canPress;
            Confirm = confirm;
        }

        public bool CanPress()
        {
            return _canPress == null || _canPress.Invoke();
        }
    }
}
