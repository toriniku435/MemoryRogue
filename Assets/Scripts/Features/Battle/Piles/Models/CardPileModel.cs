using System.Collections.Generic;
using R3;
using ToriStudio.MemoryRogue.Features.Cards;

namespace ToriStudio.MemoryRogue.Features.Battle
{
    /// <summary>
    /// カードの束1つ（山札・手札・捨て札・パージなど）。出入りを1枚ずつ知らせる。
    /// どの束からどの束へ動かすかは BattleCardPilesModel が決める
    /// </summary>
    public sealed class CardPileModel
    {
        private readonly List<CardData> _cards;

        public IReadOnlyList<CardData> Cards => _cards;
        public bool IsEmpty => _cards.Count == 0;
        public int Count => _cards.Count;

        private readonly Subject<CardData> _cardAdded = new Subject<CardData>();
        public Observable<CardData> CardAdded => _cardAdded;

        private readonly Subject<CardData> _cardRemoved = new Subject<CardData>();
        public Observable<CardData> CardRemoved => _cardRemoved;

        private readonly Subject<Unit> _cleared = new Subject<Unit>();
        public Observable<Unit> Cleared => _cleared;

        // 出入りを区別せず中身が変わったときに1本で届く（並べ替えでは来ない）
        private readonly Subject<Unit> _changed = new Subject<Unit>();
        public Observable<Unit> Changed => _changed;

        public CardPileModel(CardData[] cards)
        {
            _cards = new List<CardData>(cards);
        }

        public void AddCard(CardData card)
        {
            _cards.Add(card);
            _cardAdded.OnNext(card);
            _changed.OnNext(Unit.Default);
        }

        public void MoveAllTo(CardPileModel targetPile)
        {
            while (_cards.Count > 0)
            {
                var card = _cards[0];
                // 束ごと付け替えず1枚ずつ抜くのは、移動元の CardRemoved を確実に流すため
                RemoveCard(card);
                targetPile.AddCard(card);
            }
        }

        public void RemoveCard(CardData card)
        {
            if (_cards.Remove(card))
            {
                _cardRemoved.OnNext(card);
                _changed.OnNext(Unit.Default);
            }
        }

        // 同じカードが複数あるとき、どの1枚を抜くかを呼び出し側が決めるためのもの（RemoveCard は先頭の1枚を抜く）
        public bool RemoveCardAt(int index, CardData expected)
        {
            if (index < 0 || index >= _cards.Count || _cards[index] != expected) return false;

            _cards.RemoveAt(index);
            _cardRemoved.OnNext(expected);
            _changed.OnNext(Unit.Default);
            return true;
        }

        public void Clear()
        {
            _cards.Clear();
            _cleared.OnNext(Unit.Default);
            _changed.OnNext(Unit.Default);
        }

        public void Shuffle(System.Random random)
        {
            int n = _cards.Count;
            while (n > 1)
            {
                n--;
                int k = random.Next(n + 1);
                var value = _cards[k];
                _cards[k] = _cards[n];
                _cards[n] = value;
            }
        }

        public CardData GetCardAt(int index)
        {
            return _cards[index];
        }
    }
}
