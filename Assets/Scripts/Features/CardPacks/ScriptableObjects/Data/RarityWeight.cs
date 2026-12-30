using System;
using UnityEngine;
using ToriStudio.MemoryRogue.Features.Cards;

namespace ToriStudio.MemoryRogue.Features.CardPacks
{
    /// <summary>
    /// レアリティ1つ分の当たりやすさ。重みは相対値で、合計がいくつでも構わない。
    /// 重み0か、そのレアリティが入っていなければ出ない。
    /// </summary>
    [Serializable]
    public sealed class RarityWeight
    {
        [SerializeField] private CardRarity _rarity;
        [SerializeField][Min(0)] private int _weight;

        public CardRarity Rarity => _rarity;
        public int Weight => _weight;
    }
}
