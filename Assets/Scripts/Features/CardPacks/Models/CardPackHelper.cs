using System.Collections.Generic;
using System.Linq;
using ToriStudio.MemoryRogue.Features.Cards;

namespace ToriStudio.MemoryRogue.Features.CardPacks
{
    /// <summary>
    /// 複数のパックにまたがる計算。1つのパックの中身は CardPackData が答える。
    /// </summary>
    public static class CardPackHelper
    {
        // パックの中身と others を合わせ、重複と空欄を除いて、レアリティの低い順（同じなら最初に出てきた順）に並べる
        public static IReadOnlyList<CardData> CreateCardList(
            IEnumerable<CardPackData> packs,
            IEnumerable<CardData> others = null)
        {
            return packs
                .Where(pack => pack != null)
                .SelectMany(pack => pack.Cards)
                .Concat(others ?? Enumerable.Empty<CardData>())
                .Where(card => card != null)
                .Distinct()
                .OrderBy(card => (int)card.Rarity)
                .ToList();
        }
    }
}
