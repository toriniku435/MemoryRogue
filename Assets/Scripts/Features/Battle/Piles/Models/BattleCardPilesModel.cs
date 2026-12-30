using System.Collections.Generic;
using ToriStudio.MemoryRogue.Features.Cards;
using ToriStudio.MemoryRogue.Features.Statuses;

namespace ToriStudio.MemoryRogue.Features.Battle
{
    /// <summary>
    /// プレイヤーのカードの置き場（山札・手札・実行待ち・捨て札・パージ・次の手札に戻る分）と、手札から選んでいる状態。
    /// カードはいつもどれか1か所にあり、置き場の間の移動はここの操作だけで行う。
    /// </summary>
    public sealed class BattleCardPilesModel
    {
        // 状態効果で増減する前の枚数
        public const int MaxHandSize = 5;
        public const int MaxQueuedCards = 3;

        private readonly System.Random _random;

        public CardPileModel Deck { get; }
        public CardPileModel Hand { get; }
        public CardPileModel Discard { get; }
        // この戦闘の間は山札に戻らない
        public CardPileModel Purge { get; }
        // ループバックで次の手札に戻る分。画面には出さず、次に引くときにほかより先に手札へ入る
        public CardPileModel Returning { get; }
        public ExecutionQueueModel ExecutionQueue { get; }
        public CardSelectionModel Selection { get; }
        // 手札と実行待ちの表示が、カードがどこから来て（どこへ行って）いるかを見分ける。移している間だけ true
        public bool IsReturningToHand { get; private set; }
        public bool IsTakingNextQueuedCard { get; private set; }
        public int HandCount => Hand.Count;
        public IReadOnlyList<CardData> HandCards => Hand.Cards;
        // パージ以外のどこにも残っていない（敗北）
        public bool IsExhausted =>
            Deck.IsEmpty && Hand.IsEmpty && Discard.IsEmpty && Returning.IsEmpty && ExecutionQueue.Count == 0 && !Purge.IsEmpty;

        public BattleCardPilesModel(
            CardPileModel deck,
            CardPileModel hand,
            CardPileModel discard,
            CardPileModel purge = null,
            CardSelectionModel selection = null,
            ExecutionQueueModel executionQueue = null,
            System.Random random = null)
        {
            Deck = deck;
            Hand = hand;
            Discard = discard;
            Purge = purge ?? new CardPileModel(new CardData[0]);
            Returning = new CardPileModel(new CardData[0]);
            Selection = selection ?? new CardSelectionModel();
            ExecutionQueue = executionQueue ?? new ExecutionQueueModel(MaxQueuedCards);
            _random = random ?? new System.Random();
        }

        // 戻った分も手札の枚数に数える。山札が尽きたら捨て札を混ぜ直し、どちらも空なら引けた所まで
        public void Draw(int handSize)
        {
            Returning.MoveAllTo(Hand);

            while (Hand.Count < handSize)
            {
                if (Deck.IsEmpty)
                {
                    if (Discard.IsEmpty) break;
                    Discard.MoveAllTo(Deck);
                    Deck.Shuffle(_random);
                }

                var drawnCard = Deck.GetCardAt(0);
                Deck.RemoveCard(drawnCard);
                Hand.AddCard(drawnCard);
            }
        }

        public bool TryQueue(QueuedCard queued, List<(CardData Card, int Index)> handRemovals)
        {
            if (!ExecutionQueue.TryAdd(queued)) return false;
            RemoveFromHand(handRemovals);
            return true;
        }

        public QueuedCard ReturnToHand(int index)
        {
            IsReturningToHand = true;
            try
            {
                var queued = ExecutionQueue.RemoveAt(index);
                if (queued == null) return null;

                Hand.AddCard(queued.Card);
                foreach (var card in queued.PurgeCards)
                {
                    Hand.AddCard(card);
                }
                return queued;
            }
            finally
            {
                IsReturningToHand = false;
            }
        }

        public QueuedCard TakeNextQueuedCard()
        {
            IsTakingNextQueuedCard = true;
            try
            {
                return ExecutionQueue.RemoveAt(0);
            }
            finally
            {
                IsTakingNextQueuedCard = false;
            }
        }

        public void DiscardLeftoverQueuedCards()
        {
            while (ExecutionQueue.Count > 0)
            {
                var leftover = ExecutionQueue.RemoveAt(0);
                Discard.AddCard(leftover.Card);
                foreach (var card in leftover.PurgeCards)
                {
                    Discard.AddCard(card);
                }
            }
        }

        public void Send(CardData card, CardDestination destination)
        {
            PileOf(destination).AddCard(card);
        }

        public bool PurgeFromDiscardOrReturning(CardData card)
        {
            var from = Holds(Discard, card) ? Discard : Holds(Returning, card) ? Returning : null;
            if (from == null) return false;
            from.RemoveCard(card);
            Purge.AddCard(card);
            return true;
        }

        public void DiscardHand()
        {
            Hand.MoveAllTo(Discard);
        }

        // 同じカードが複数あると先頭から抜くと押したのとは別の1枚が抜けて見えるので、位置で抜く。
        // 前の位置がずれないよう後ろから抜き、位置が分からないもの（-1）は先頭から抜く
        private void RemoveFromHand(List<(CardData Card, int Index)> removals)
        {
            removals.Sort((a, b) => b.Index.CompareTo(a.Index));
            foreach (var (card, index) in removals)
            {
                if (!Hand.RemoveCardAt(index, card))
                {
                    Hand.RemoveCard(card);
                }
            }
        }

        private CardPileModel PileOf(CardDestination destination)
        {
            switch (destination)
            {
                case CardDestination.Purge: return Purge;
                case CardDestination.ReturnToHand: return Returning;
                default: return Discard;
            }
        }

        private bool Holds(CardPileModel pile, CardData card)
        {
            foreach (var c in pile.Cards)
            {
                if (c == card) return true;
            }
            return false;
        }
    }
}
