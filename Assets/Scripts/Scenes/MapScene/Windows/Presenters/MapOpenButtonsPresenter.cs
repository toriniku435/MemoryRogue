using ToriStudio.Framework2D.VContainer;
using ToriStudio.MemoryRogue.Foundation.Localization;
using ToriStudio.MemoryRogue.Foundation.Presenters;

namespace ToriStudio.MemoryRogue.MapScene.Windows
{
    /// <summary>
    /// マップに置いた、ウインドウを開くボタン（敵詳細・ユニット強化・コマンドビルド・ショップ・メニュー）の Presenter を作って持つ。
    /// 敵詳細は、全部踏破した後は見せる相手がいないので押せない。
    /// </summary>
    public sealed class MapOpenButtonsPresenter : PresenterBase
    {
        private readonly MapWindowViews _views;
        private readonly MapWindowService _windowService;
        private readonly PresenterGroup _buttons = new PresenterGroup();

        public MapOpenButtonsPresenter(MapWindowViews views, MapWindowService windowService)
        {
            _views = views;
            _windowService = windowService;
        }

        protected override void OnInitialize()
        {
            _buttons.Add(new WindowOpenButtonPresenter(
                _views.EnemyDetailButton,
                _views.EnemyDetailLabel,
                UiTextKey.EnemyDetail,
                _windowService.OpenEnemyDetail,
                _windowService.HasNextStage));
            _buttons.Add(new WindowOpenButtonPresenter(
                _views.UnitUpgradeButton,
                _views.UnitUpgradeLabel,
                UiTextKey.UnitUpgrade,
                _windowService.OpenUnitUpgrade));
            _buttons.Add(new WindowOpenButtonPresenter(
                _views.DeckEditButton,
                _views.DeckEditLabel,
                UiTextKey.DeckEdit,
                _windowService.OpenDeckEdit));
            _buttons.Add(new WindowOpenButtonPresenter(
                _views.CardShopButton,
                _views.CardShopLabel,
                UiTextKey.CardShop,
                _windowService.OpenCardShop));
            _buttons.Add(new WindowOpenButtonPresenter(
                _views.MenuButton,
                _views.MenuLabel,
                UiTextKey.Menu,
                _windowService.OpenMenu));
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
