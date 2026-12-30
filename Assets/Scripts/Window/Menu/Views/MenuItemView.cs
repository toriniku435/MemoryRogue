using R3;
using UnityEngine;
using ToriStudio.Framework2D.VContainer;
using ToriStudio.MemoryRogue.Foundation.Views;

namespace ToriStudio.MemoryRogue.Window.Menu.Views
{
    /// <summary>
    /// メニューのボタン1つ（MenuWindowView が ItemTemplate を複製する）。押されたことを伝えるだけ。
    /// </summary>
    public sealed class MenuItemView : ManagedComponentBase
    {
        [SerializeField] private CommonButton _button;
        [SerializeField] private CommonText _label;
        [SerializeField] private Color _normalColor = new Color32(0xE8, 0xFA, 0xFF, 0xFF);
        [SerializeField] private Color _dangerColor = new Color32(0xFF, 0x2E, 0xC4, 0xFF);

        private readonly Subject<Unit> _clicked = new Subject<Unit>();
        public Observable<Unit> Clicked => _clicked;

        public RectTransform RectTransform => (RectTransform)transform;

        protected override void OnInitialize()
        {
            _button.RegisterClick(HandleClicked);
        }

        public void SetLabel(string text)
        {
            _label.SetText(text);
        }

        public void SetDanger(bool isDanger)
        {
            _label.color = isDanger ? _dangerColor : _normalColor;
        }

        public void SetInteractable(bool interactable)
        {
            _button.interactable = interactable;
        }

        private void HandleClicked()
        {
            _clicked.OnNext(Unit.Default);
        }
    }
}
