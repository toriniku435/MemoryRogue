using System;
using ToriStudio.MemoryRogue.Features.Cards;

namespace ToriStudio.MemoryRogue.Features.CardPacks
{
    /// <summary>
    /// シングル購入の決まり（レアリティごとの値段と、1種類につき買える数）。
    /// 数値は RunBalance が持ち、この形にして渡す（Model はアセットを受け取らない）。
    /// </summary>
    public sealed class SinglePurchaseRule
    {
        private readonly int _normalPrice;
        private readonly int _rarePrice;
        private readonly int _epicPrice;

        // キャンペーンを通しての数
        public int LimitPerCard { get; }

        // 呼び出し元から決まりが渡されなかったときの既定値
        public static SinglePurchaseRule Default => new SinglePurchaseRule(40, 90, 180, 3);

        public SinglePurchaseRule(int normalPrice, int rarePrice, int epicPrice, int limitPerCard)
        {
            _normalPrice = Math.Max(0, normalPrice);
            _rarePrice = Math.Max(0, rarePrice);
            _epicPrice = Math.Max(0, epicPrice);
            LimitPerCard = Math.Max(0, limitPerCard);
        }

        // 係数をかける前
        public int BasePriceOf(CardRarity rarity)
        {
            switch (rarity)
            {
                case CardRarity.Rare: return _rarePrice;
                case CardRarity.Epic: return _epicPrice;
                default: return _normalPrice;
            }
        }
    }
}
