using UnityEngine;

namespace ToriStudio.MemoryRogue.BattleScene.Piles
{
    /// <summary>
    /// カードが飛んでいく先・飛んでくる元の位置（山札・捨て札・パージ・手札・実行リスト）。
    /// 位置だけを渡し、手札と実行リストがそれぞれの山の View を知らずに済むようにする
    /// </summary>
    public sealed class CardFlightAnchors
    {
        public Transform Deck { get; }
        public Transform Discard { get; }
        // パージの山が無いシーンでは null
        public Transform Purge { get; }
        public Transform Hand { get; }
        public Transform ExecutionQueue { get; }

        public CardFlightAnchors(
            Transform deck,
            Transform discard,
            Transform purge,
            Transform hand,
            Transform executionQueue)
        {
            Deck = deck;
            Discard = discard;
            Purge = purge;
            Hand = hand;
            ExecutionQueue = executionQueue;
        }

        public static CardFlightAnchors From(PileViews piles, HandViews hand, ExecutionQueueViews queue)
        {
            return new CardFlightAnchors(
                piles.Deck.transform,
                piles.Discard.transform,
                piles.Purge != null ? piles.Purge.transform : null,
                hand.HandParent,
                queue.QueueParent);
        }
    }
}
