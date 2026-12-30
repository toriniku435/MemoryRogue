using System.Collections.Generic;
using R3;

namespace ToriStudio.MemoryRogue.Features.Cards
{
    /// <summary>
    /// デッキ1つの編集中の状態。所持数は固定で、その内訳を「デッキに入っている分」と「まだ入れていない分」で持つ。
    /// 2つのリストの辻褄が合わなくなる余地を無くすため、引き算は表示側ではなくここで行う。
    /// </summary>
    public sealed class DeckEditModel
    {
        private readonly List<CardData> _cardOrder = new List<CardData>();
        private readonly Dictionary<CardData, int> _ownedCounts = new Dictionary<CardData, int>();
        private readonly Dictionary<CardData, int> _deckCounts = new Dictionary<CardData, int>();
        // 変更があるかを比べるため
        private readonly Dictionary<CardData, int> _initialDeckCounts = new Dictionary<CardData, int>();

        private readonly Subject<Unit> _changed = new Subject<Unit>();
        public Observable<Unit> Changed => _changed;

        public int MaxDeckSize { get; }

        // 並び順は問わない
        public bool IsDirty
        {
            get
            {
                foreach (var pair in _deckCounts)
                {
                    if (_initialDeckCounts[pair.Key] != pair.Value) return true;
                }
                return false;
            }
        }

        public int DeckCount
        {
            get
            {
                int total = 0;
                foreach (var count in _deckCounts.Values)
                {
                    total += count;
                }
                return total;
            }
        }

        // 保存できる枚数か（ちょうど上限）。入れ替えのために一時的に超えられないと抜く順番を強いられるので、
        // 編集中は超えてよく、判定は保存のときだけ行う。
        public bool IsDeckValid => DeckCount == MaxDeckSize;

        public DeckEditModel(IReadOnlyList<CardData> ownedCards, IReadOnlyList<CardData> deck, int maxDeckSize)
        {
            MaxDeckSize = maxDeckSize;

            foreach (var card in ownedCards)
            {
                if (card == null) continue;
                Register(card);
                _ownedCounts[card]++;
            }

            foreach (var card in deck)
            {
                if (card == null) continue;
                Register(card);

                // デッキにあるカードは必ず所持している扱いにする（所持数より多ければ所持数を引き上げる）
                _deckCounts[card]++;
                if (_deckCounts[card] > _ownedCounts[card])
                {
                    _ownedCounts[card] = _deckCounts[card];
                }
            }

            foreach (var pair in _deckCounts)
            {
                _initialDeckCounts[pair.Key] = pair.Value;
            }
        }

        // デッキに入れている分も含む
        public CardData[] CreateOwnedCards()
        {
            var owned = new List<CardData>();
            foreach (var card in _cardOrder)
            {
                for (int i = 0; i < _ownedCounts[card]; i++)
                {
                    owned.Add(card);
                }
            }
            return owned.ToArray();
        }

        // 所持している分と投入上限を超える分は入れない
        public void ReplaceDeck(IReadOnlyList<CardData> deck)
        {
            foreach (var card in _cardOrder)
            {
                _deckCounts[card] = 0;
            }
            foreach (var card in deck)
            {
                if (card == null || !_deckCounts.ContainsKey(card)) continue;
                if (!CanAddToDeck(card)) continue;
                _deckCounts[card]++;
            }
            _changed.OnNext(Unit.Default);
        }

        // 所持リストの表示枚数でもある
        public int GetAvailableCount(CardData card)
        {
            return GetOwnedCount(card) - GetDeckCount(card);
        }

        public int GetOwnedCount(CardData card)
        {
            return card != null && _ownedCounts.TryGetValue(card, out var count) ? count : 0;
        }

        public int GetDeckCount(CardData card)
        {
            return card != null && _deckCounts.TryGetValue(card, out var count) ? count : 0;
        }

        public IReadOnlyList<CardData> CreateAvailableCards()
        {
            var cards = new List<CardData>();
            foreach (var card in _cardOrder)
            {
                if (GetAvailableCount(card) > 0)
                {
                    cards.Add(card);
                }
            }

            return cards;
        }

        public IReadOnlyList<CardData> CreateDeckCards()
        {
            var cards = new List<CardData>();
            foreach (var card in _cardOrder)
            {
                if (GetDeckCount(card) > 0)
                {
                    cards.Add(card);
                }
            }

            return cards;
        }

        public CardData[] CreateDeck()
        {
            var deck = new List<CardData>(DeckCount);
            foreach (var card in _cardOrder)
            {
                for (int i = 0; i < GetDeckCount(card); i++)
                {
                    deck.Add(card);
                }
            }

            return deck.ToArray();
        }

        // デッキの枚数の上限は超えても入れられる（保存のときに IsDeckValid で判定する）。
        public bool CanAddToDeck(CardData card)
        {
            return GetAvailableCount(card) > 0 && DeckRule.CanAddCopy(card, GetDeckCount(card));
        }

        public bool CanRemoveFromDeck(CardData card)
        {
            return GetDeckCount(card) > 0;
        }

        public bool TryAddToDeck(CardData card)
        {
            if (!CanAddToDeck(card)) return false;

            _deckCounts[card]++;
            _changed.OnNext(Unit.Default);
            return true;
        }

        public bool TryRemoveFromDeck(CardData card)
        {
            if (!CanRemoveFromDeck(card)) return false;

            _deckCounts[card]--;
            _changed.OnNext(Unit.Default);
            return true;
        }

        // 増減のたびに並びが変わらないよう、表示順は最初に見つかった順で固定する
        private void Register(CardData card)
        {
            if (_ownedCounts.ContainsKey(card)) return;

            _cardOrder.Add(card);
            _ownedCounts[card] = 0;
            _deckCounts[card] = 0;
        }
    }
}
