using UnityEngine;
using ToriStudio.WindowHosting;
using ToriStudio.MemoryRogue.Common.PackageImpl.WindowHosting;
using ToriStudio.MemoryRogue.Features.Units;
using ToriStudio.MemoryRogue.Window.EnemyDetail.Presenters;

namespace ToriStudio.MemoryRogue.Window.EnemyDetail.Initializer
{
    /// <summary>
    /// 次に戦う相手の詳細（EnemyDetailWindow.prefab）のコンポジションルート。Presenter を作るだけ。
    /// </summary>
    public sealed class EnemyDetailWindowInitializer : WindowInitializerBase<EnemyDetailInitData, EnemyDetailPresenter>
    {
        [SerializeField] private EnemyDetailWindowView _view;

        protected override EnemyDetailPresenter Initialize(EnemyDetailInitData data)
        {
            return new EnemyDetailPresenter(_view, data.CurrentStage, data.AssetLoader);
        }
    }
}
