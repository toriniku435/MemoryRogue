using System;
using ToriStudio.Framework2D.VContainer;
using ToriStudio.MemoryRogue.Foundation.Localization;
using ToriStudio.MemoryRogue.Foundation.Presenters;

namespace ToriStudio.MemoryRogue.BattleScene.Windows
{
    /// <summary>
    /// 戦闘の画面に置いた、ウインドウを開くボタン（メニューとログ）の Presenter を作って持つ。ログは読み口が要るので、司令塔に頼んで開いてもらう。
    /// 捨て札・パージの山のクリックは、その山の Presenter が受ける。
    /// </summary>
    public sealed class BattleOpenButtonsPresenter : PresenterBase
    {
        private readonly BattleWindowViews _views;
        private readonly BattleWindowService _windowService;
        private readonly Action _onLogRequested;
        private readonly PresenterGroup _buttons = new PresenterGroup();

        public BattleOpenButtonsPresenter(BattleWindowViews views, BattleWindowService windowService, Action onLogRequested)
        {
            _views = views;
            _windowService = windowService;
            _onLogRequested = onLogRequested;
        }

        protected override void OnInitialize()
        {
            _buttons.Add(new WindowOpenButtonPresenter(
                _views.MenuButton,
                _views.MenuButtonLabel,
                UiTextKey.Menu,
                _windowService.OpenMenu));
            _buttons.Add(new WindowOpenButtonPresenter(
                _views.LogButton,
                _views.LogButtonLabel,
                UiTextKey.BattleLog,
                _onLogRequested));
        }

        protected override void OnDispose()
        {
            _buttons.Dispose();
        }

        // ラベルは各ボタンの Presenter が自分で引き直す
        protected override void OnLocaleChanged()
        {
        }
    }
}
