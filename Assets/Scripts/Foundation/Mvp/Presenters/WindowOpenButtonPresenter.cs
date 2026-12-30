using System;
using ToriStudio.Framework2D.VContainer;
using ToriStudio.MemoryRogue.Foundation.Localization;
using ToriStudio.MemoryRogue.Foundation.Views;

namespace ToriStudio.MemoryRogue.Foundation.Presenters
{
    /// <summary>
    /// シーンに置いた「ウインドウを開くボタン」。押されたら onClick（Handler の Show）を呼び、ラベルを言語に合わせる。
    /// ウインドウの Presenter は自分を開くボタンを知らない。
    /// </summary>
    public sealed class WindowOpenButtonPresenter : PresenterBase
    {
        private readonly CommonButton _button;
        private readonly CommonText _label;
        private readonly UiTextKey _labelKey;
        private readonly Action _onClick;
        private readonly Func<bool> _canPress;

        // 初期化のときに見る。null なら常に押せる
        public WindowOpenButtonPresenter(
            CommonButton button,
            CommonText label,
            UiTextKey labelKey,
            Action onClick,
            Func<bool> canPress = null)
        {
            _button = button;
            _label = label;
            _labelKey = labelKey;
            _onClick = onClick;
            _canPress = canPress;
        }

        protected override void OnInitialize()
        {
            _button.RegisterClick(HandleClick);
            if (_canPress != null)
            {
                _button.interactable = _canPress.Invoke();
            }
            ApplyLabel();
        }

        protected override void OnDispose()
        {
        }

        protected override void OnLocaleChanged()
        {
            ApplyLabel();
        }

        private void ApplyLabel()
        {
            if (_label != null)
            {
                _label.SetText(LocalizationHelper.GetUiText(_labelKey));
            }
        }

        private void HandleClick()
        {
            _onClick.Invoke();
        }
    }
}
