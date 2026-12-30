using UnityEngine;
using ToriStudio.WindowHosting;
using ToriStudio.MemoryRogue.Common.PackageImpl.WindowHosting;
using ToriStudio.MemoryRogue.Window.CardCollection.Presenters;
using ToriStudio.MemoryRogue.Window.CardCollection.Views;

namespace ToriStudio.MemoryRogue.Window.CardCollection.Initializer
{
    /// <summary>
    /// カードのコレクション（CardCollectionWindow.prefab）のコンポジションルート。Presenter を作るだけ。
    /// </summary>
    public sealed class CardCollectionWindowInitializer : WindowInitializerBase<CardCollectionInitData, CardCollectionPresenter>
    {
        [SerializeField] private CardCollectionWindowView _view;

        protected override CardCollectionPresenter Initialize(CardCollectionInitData data)
        {
            return new CardCollectionPresenter(_view, data.Packs, data.AllCards, data.GetDiscoveredIds);
        }
    }
}
