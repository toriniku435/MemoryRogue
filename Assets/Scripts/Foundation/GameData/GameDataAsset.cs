using UnityEngine;
using ToriStudio.MemoryRogue.Foundation.AssetLoading;

namespace ToriStudio.MemoryRogue.Foundation.GameData
{
    /// <summary>
    /// ゲームが使う ScriptableObject の基底。Game Data ウインドウがこれを並べ、カテゴリは DataCategoryAttribute で決める。
    /// AssetReference を持つ型は AddAssetReferences で全部を list に足す（漏れは AssetReferenceDeclarationTests）。
    /// </summary>
    public abstract class GameDataAsset : ScriptableObject
    {
        public virtual string DisplayName => name;

        public virtual void AddAssetReferences(AssetReferenceList list)
        {
        }
    }
}
