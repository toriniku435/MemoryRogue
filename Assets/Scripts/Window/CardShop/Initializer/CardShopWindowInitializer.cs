using UnityEngine;
using ToriStudio.WindowHosting;
using ToriStudio.MemoryRogue.Common.PackageImpl.WindowHosting;
using ToriStudio.MemoryRogue.Window.CardShop.Presenters;
using ToriStudio.MemoryRogue.Window.CardShop.Views;

namespace ToriStudio.MemoryRogue.Window.CardShop.Initializer
{
    /// <summary>
    /// ショップ（CardShopWindow.prefab）のコンポジションルート。Presenter を作るだけ。
    /// </summary>
    public sealed class CardShopWindowInitializer : WindowInitializerBase<CardShopInitData, CardShopPresenter>
    {
        [SerializeField] private CardShopWindowView _view;

        protected override CardShopPresenter Initialize(CardShopInitData data)
        {
            return new CardShopPresenter(_view, data);
        }
    }
}
