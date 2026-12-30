using System.Collections.Generic;
using ToriStudio.MemoryRogue.Features.Cards;
using ToriStudio.MemoryRogue.Foundation.Specs;

namespace ToriStudio.MemoryRogue.Features.Units
{
    /// <summary>
    /// 毎ターン、持っているカードを並べた順にそのまま使う（最大行動回数まで）。
    /// 運に左右されないので、チュートリアルの練習相手のように何が起きるかを決めておきたい敵に使う。
    /// </summary>
    [SpecId("FixedOrder", "並び順どおり")]
    public sealed class FixedOrderEnemyCardPicker : IEnemyCardPicker
    {
        public IReadOnlyList<CardData> Pick(
            IReadOnlyList<CardData> cards,
            int minActionCount,
            int maxActionCount,
            EnemyPickContext context)
        {
            var picked = new List<CardData>();
            if (cards == null) return picked;
            for (int i = 0; i < cards.Count && picked.Count < maxActionCount; i++)
            {
                picked.Add(cards[i]);
            }
            return picked;
        }
    }
}
