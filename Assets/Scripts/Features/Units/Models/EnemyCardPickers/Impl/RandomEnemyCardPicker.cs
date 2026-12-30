using System;
using System.Collections.Generic;
using ToriStudio.MemoryRogue.Features.Cards;
using ToriStudio.MemoryRogue.Foundation.Specs;

namespace ToriStudio.MemoryRogue.Features.Units
{
    /// <summary>
    /// 行動回数を [min, max] から一様ランダムに決め、その回数だけ一様ランダムに選ぶ。
    /// 敵のカードは消費されないので重複を許す。
    /// </summary>
    [SpecId("Random", "ランダム")]
    public sealed class RandomEnemyCardPicker : IEnemyCardPicker
    {
        private readonly Random _defaultRandom = new Random();

        public IReadOnlyList<CardData> Pick(
            IReadOnlyList<CardData> cards,
            int minActionCount,
            int maxActionCount,
            EnemyPickContext context)
        {
            if (cards == null || cards.Count == 0 || maxActionCount <= 0)
            {
                return Array.Empty<CardData>();
            }

            var random = context.Random ?? _defaultRandom;
            int min = Math.Max(0, minActionCount);
            int actionCount = min >= maxActionCount ? maxActionCount : random.Next(min, maxActionCount + 1);
            if (actionCount <= 0)
            {
                return Array.Empty<CardData>();
            }

            var picked = new CardData[actionCount];
            for (int i = 0; i < actionCount; i++)
            {
                picked[i] = cards[random.Next(cards.Count)];
            }

            return picked;
        }
    }
}
