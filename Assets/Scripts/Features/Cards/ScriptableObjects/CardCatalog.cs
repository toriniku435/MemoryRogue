using UnityEngine;
using ToriStudio.MemoryRogue.Foundation.MasterData;

namespace ToriStudio.MemoryRogue.Features.Cards
{
    /// <summary>
    /// ゲームに存在するすべてのカード（敵だけが使うものも）。カードを足したらここにも足す（MasterDataCatalogTests が漏れを見つける）。
    /// </summary>
    [CreateAssetMenu(fileName = "CardCatalog", menuName = "MasterData/CardCatalog")]
    public sealed class CardCatalog : MasterDataCatalog<CardData>
    {
    }
}
