using System;
using System.Collections.Generic;
using System.Linq;
using ToriStudio.MemoryRogue.Features.Cards;

namespace ToriStudio.MemoryRogue.Features.CardPacks
{
    /// <summary>
    /// カードの買い物1回分の決まり（何が並ぶか、値段、残りの数、買えるか）と、トークンと買ったもの。
    /// 何を選んでいるか・何個買うかは画面のもの。シングルは1種類あたり SinglePurchaseRule.LimitPerCard 個まで（これまでの分も数える）。
    /// </summary>
    public sealed class CardPurchaseModel
    {
        private readonly List<CardData> _purchasedCards = new List<CardData>();
        private readonly List<CardData> _purchasedSingles = new List<CardData>();
        private readonly Dictionary<CardData, int> _priorSingleCounts = new Dictionary<CardData, int>();
        private readonly Dictionary<CardData, int> _ownedCounts = new Dictionary<CardData, int>();
        private readonly Random _random;
        private readonly float _priceMultiplier;
        private readonly SinglePurchaseRule _singleRule;

        public IReadOnlyList<CardPackData> Packs { get; }

        // 並べているパックのどれかに入っているもの（重複なし、レアリティの低い順）
        public IReadOnlyList<CardData> Singles { get; }

        public int SingleLimit => _singleRule.LimitPerCard;

        public int Tokens { get; private set; }

        public IReadOnlyList<CardData> PurchasedCards => _purchasedCards;

        public IReadOnlyList<CardData> PurchasedSingles => _purchasedSingles;

        public CardPurchaseModel(
            IReadOnlyList<CardPackData> packs,
            int tokens,
            Random random,
            float priceMultiplier = 1f,
            SinglePurchaseRule singleRule = null,
            IReadOnlyList<CardData> priorSinglePurchases = null,
            IReadOnlyList<CardData> ownedCards = null)
        {
            Packs = packs ?? new CardPackData[0];
            Tokens = tokens;
            _random = random;
            _priceMultiplier = Math.Max(0f, priceMultiplier);
            _singleRule = singleRule ?? SinglePurchaseRule.Default;
            Singles = CardPackHelper.CreateCardList(Packs);

            Count(priorSinglePurchases, _priorSingleCounts);
            Count(ownedCards, _ownedCounts);
        }

        public int PriceOf(CardPackData pack)
        {
            return pack == null ? 0 : Multiply(pack.Price);
        }

        public int PriceOfSingle(CardData card)
        {
            return card == null ? 0 : Multiply(_singleRule.BasePriceOf(card.Rarity));
        }

        // これまでと今回買った分を引く
        public int RemainingOf(CardData card)
        {
            if (card == null) return 0;
            _priorSingleCounts.TryGetValue(card, out int prior);
            int bought = _purchasedSingles.Count(c => c == card);
            return Math.Max(0, _singleRule.LimitPerCard - prior - bought);
        }

        // パックから出た分も含む
        public int OwnedCountOf(CardData card)
        {
            if (card == null) return 0;
            _ownedCounts.TryGetValue(card, out int owned);
            return owned + _purchasedCards.Count(c => c == card);
        }

        public bool CanBuyPack(CardPackData pack, int quantity)
        {
            return pack != null && PriceOf(pack) * quantity <= Tokens;
        }

        public bool CanBuySingle(CardData card, int quantity)
        {
            return card != null && quantity <= RemainingOf(card) && PriceOfSingle(card) * quantity <= Tokens;
        }

        // 買えなければ空
        public CardData[] BuyPack(CardPackData pack, int quantity)
        {
            if (!CanBuyPack(pack, quantity)) return new CardData[0];

            Tokens -= PriceOf(pack) * quantity;
            var bought = pack.Open(quantity, _random);
            _purchasedCards.AddRange(bought);
            return bought;
        }

        // 買えなければ空
        public CardData[] BuySingle(CardData card, int quantity)
        {
            if (!CanBuySingle(card, quantity)) return new CardData[0];

            Tokens -= PriceOfSingle(card) * quantity;
            var bought = Enumerable.Repeat(card, quantity).ToArray();
            _purchasedSingles.AddRange(bought);
            _purchasedCards.AddRange(bought);
            return bought;
        }

        private void Count(IReadOnlyList<CardData> cards, Dictionary<CardData, int> counts)
        {
            foreach (var card in cards ?? new CardData[0])
            {
                if (card == null) continue;
                counts.TryGetValue(card, out int count);
                counts[card] = count + 1;
            }
        }

        private int Multiply(int price)
        {
            return (int)Math.Round(price * _priceMultiplier, MidpointRounding.AwayFromZero);
        }
    }
}
