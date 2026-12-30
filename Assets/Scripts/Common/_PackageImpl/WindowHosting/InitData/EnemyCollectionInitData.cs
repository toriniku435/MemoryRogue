using System;
using System.Collections.Generic;
using ToriStudio.WindowHosting;
using ToriStudio.MemoryRogue.Common.AssetLoading;
using ToriStudio.MemoryRogue.Features.Units;

namespace ToriStudio.MemoryRogue.Common.PackageImpl.WindowHosting
{
    /// <summary>
    /// エネミーのコレクション（敵詳細と同じ View の、別のプレハブ）。並べる敵はタイトルが決めて、ただのリストで渡す。
    /// </summary>
    public sealed class EnemyCollectionInitData : WindowInitData<EmptyShowData>, ICatalogWindowData
    {
        public WindowId Id => WindowId.EnemyCollection;

        // 並べる順
        public IReadOnlyList<EnemyData> Enemies { get; }

        // 開くたびに聞き直す
        public Func<ISet<string>> GetDiscoveredIds { get; }

        // シーンのもの。読んだ見た目はシーンを出るまで持つ
        public AssetLoader AssetLoader { get; }

        public EnemyCollectionInitData(
            IReadOnlyList<EnemyData> enemies,
            Func<ISet<string>> getDiscoveredIds,
            AssetLoader assetLoader)
        {
            Enemies = enemies;
            GetDiscoveredIds = getDiscoveredIds;
            AssetLoader = assetLoader;
        }
    }
}
