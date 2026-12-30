using UnityEngine;
using ToriStudio.MemoryRogue.Foundation.MasterData;

namespace ToriStudio.MemoryRogue.Features.Units
{
    /// <summary>
    /// ゲームに存在するすべての敵（チュートリアルの練習用も）。敵を足したらここにも足す（MasterDataCatalogTests が漏れを見つける）。
    /// コレクションに並べる敵は EnemyCollectionData で、こちらとは別。
    /// </summary>
    [CreateAssetMenu(fileName = "EnemyCatalog", menuName = "MasterData/EnemyCatalog")]
    public sealed class EnemyCatalog : MasterDataCatalog<EnemyData>
    {
    }
}
