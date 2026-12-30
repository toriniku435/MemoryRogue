using System.Collections.Generic;
using ToriStudio.MemoryRogue.Features.Cards;

namespace ToriStudio.MemoryRogue.Features.Run
{
    /// <summary>
    /// ラン中のデッキ（DeckSlotCount 個まで、戦闘で使うのはアクティブな1つ）と所持カード。どのデッキも所持から組むだけで、
    /// デッキ同士で取り合わない。RunState の一部で、保存と再開は RunStateRepository がまとめて行う。
    /// </summary>
    public sealed class RunDeck
    {
        public const int DeckSlotCount = 10;

        private CardData[][] _decks = CreateEmptyDecks();

        // 空のデッキは長さ0
        public IReadOnlyList<CardData[]> Decks => _decks;

        public int ActiveDeckIndex { get; private set; }

        public CardData[] Deck => _decks[ActiveDeckIndex];

        // 同じカードを複数持つなら、その数だけ並ぶ
        public CardData[] OwnedCards { get; private set; } = new CardData[0];

        // 1種類あたりの上限を数えるためだけに持つ（買ったカードは OwnedCards にも入っている）
        public CardData[] PurchasedSingles { get; private set; } = new CardData[0];

        public bool IsEmpty
        {
            get
            {
                if (OwnedCards.Length > 0) return false;
                foreach (var deck in _decks)
                {
                    if (deck.Length > 0) return false;
                }
                return true;
            }
        }

        // 1番目に入れてアクティブにし、残りは空
        public void Initialize(CardData[] deck, CardData[] ownedCards, CardData[] purchasedSingles = null)
        {
            Initialize(new[] { deck }, 0, ownedCards, purchasedSingles);
        }

        // 足りない分は空、多い分は捨てる
        public void Initialize(
            IReadOnlyList<CardData[]> decks,
            int activeDeckIndex,
            CardData[] ownedCards,
            CardData[] purchasedSingles = null)
        {
            SetDecks(decks, activeDeckIndex);
            OwnedCards = ownedCards ?? new CardData[0];
            PurchasedSingles = purchasedSingles ?? new CardData[0];
        }

        // 所持に加えるのは AddOwnedCards
        public void AddPurchasedSingles(CardData[] cards)
        {
            if (cards == null || cards.Length == 0) return;

            var singles = new List<CardData>(PurchasedSingles);
            foreach (var card in cards)
            {
                if (card != null)
                {
                    singles.Add(card);
                }
            }

            PurchasedSingles = singles.ToArray();
        }

        public void AddOwnedCards(CardData[] cards)
        {
            if (cards == null || cards.Length == 0) return;

            var owned = new List<CardData>(OwnedCards);
            foreach (var card in cards)
            {
                if (card != null)
                {
                    owned.Add(card);
                }
            }

            OwnedCards = owned.ToArray();
        }

        public void SetDecks(IReadOnlyList<CardData[]> decks, int activeDeckIndex)
        {
            _decks = CreateEmptyDecks();
            if (decks != null)
            {
                for (int i = 0; i < decks.Count && i < DeckSlotCount; i++)
                {
                    _decks[i] = decks[i] ?? new CardData[0];
                }
            }
            ActiveDeckIndex = activeDeckIndex >= 0 && activeDeckIndex < DeckSlotCount ? activeDeckIndex : 0;
        }

        public void Clear()
        {
            _decks = CreateEmptyDecks();
            ActiveDeckIndex = 0;
            OwnedCards = new CardData[0];
            PurchasedSingles = new CardData[0];
        }

        private static CardData[][] CreateEmptyDecks()
        {
            var decks = new CardData[DeckSlotCount][];
            for (int i = 0; i < decks.Length; i++)
            {
                decks[i] = new CardData[0];
            }
            return decks;
        }
    }
}
