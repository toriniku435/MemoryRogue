using System;
using ToriStudio.WindowHosting;
using ToriStudio.MemoryRogue.Common.AssetLoading;
using ToriStudio.MemoryRogue.Features.Run;

namespace ToriStudio.MemoryRogue.Common.PackageImpl.WindowHosting
{
    /// <summary>
    /// 次に戦う相手（今いるレイヤーの敵）の詳細。
    /// </summary>
    public sealed class EnemyDetailInitData : WindowInitData<EmptyShowData>, ICatalogWindowData
    {
        public WindowId Id => WindowId.EnemyDetail;

        // 開くたびに聞く。全部踏破した後は null
        public Func<StagePlan> CurrentStage { get; }

        // シーンのもの。読んだ見た目はシーンを出るまで持つ
        public AssetLoader AssetLoader { get; }

        public EnemyDetailInitData(Func<StagePlan> currentStage, AssetLoader assetLoader)
        {
            CurrentStage = currentStage;
            AssetLoader = assetLoader;
        }
    }
}
