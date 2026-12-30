using System;
using UnityEngine;

namespace ToriStudio.MemoryRogue.BattleScene.Piles
{
    /// <summary>
    /// 山札・捨て札・パージの枚数表示。ViewHolder の中で Inspector から設定し、BattleCardPilesFacade だけが使う。
    /// </summary>
    [Serializable]
    public sealed class PileViews
    {
        [SerializeField] private CardPileCountView _deck;
        [SerializeField] private CardPileCountView _discard;
        [SerializeField] private CardPileCountView _purge;

        public CardPileCountView Deck => _deck;
        public CardPileCountView Discard => _discard;
        public CardPileCountView Purge => _purge;
    }
}
