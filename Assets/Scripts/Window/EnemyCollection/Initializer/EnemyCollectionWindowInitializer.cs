using UnityEngine;
using ToriStudio.WindowHosting;
using ToriStudio.MemoryRogue.Common.PackageImpl.WindowHosting;
using ToriStudio.MemoryRogue.Features.Units;
using ToriStudio.MemoryRogue.Window.EnemyCollection.Presenters;

namespace ToriStudio.MemoryRogue.Window.EnemyCollection.Initializer
{
    /// <summary>
    /// エネミーコレクション（EnemyCollectionWindow.prefab、View は敵詳細と同じ）のコンポジションルート。Presenter を作るだけ。
    /// </summary>
    public sealed class EnemyCollectionWindowInitializer : WindowInitializerBase<EnemyCollectionInitData, EnemyCollectionPresenter>
    {
        [SerializeField] private EnemyDetailWindowView _view;

        protected override EnemyCollectionPresenter Initialize(EnemyCollectionInitData data)
        {
            return new EnemyCollectionPresenter(_view, data.Enemies, data.GetDiscoveredIds, data.AssetLoader);
        }
    }
}
