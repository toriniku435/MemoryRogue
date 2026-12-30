using System.Collections.Generic;
using ToriStudio.MemoryRogue.Features.Cards;
using ToriStudio.MemoryRogue.Features.Units;

namespace ToriStudio.MemoryRogue.Features.Battle
{
    /// <summary>
    /// このターンにプレイヤーが実行したカードの記憶（エクスプロイトチェーンの段と、リドゥが繰り返すカード）。
    /// チェーンはターンをまたがず、リドゥも同じターンのカードしか繰り返さないので、ターンの終わりで忘れる
    /// </summary>
    public sealed class CardHistoryModel
    {
        private readonly List<CardData> _chainCards = new List<CardData>();

        public IReadOnlyList<CardData> ChainCards => _chainCards;

        // リドゥ以外で最後に実行したもの。まだ無ければ null
        public CardData PreviousCard { get; private set; }
        public UnitStatusModel PreviousTarget { get; private set; }

        // リドゥはパージを繰り返さず、この数で効かせる
        public int PreviousPurgedCount { get; private set; }

        public void AddChainStep(CardData card) => _chainCards.Add(card);

        public void ClearChain() => _chainCards.Clear();

        public void RememberPrevious(CardData card, UnitStatusModel target, int purgedCount)
        {
            PreviousCard = card;
            PreviousTarget = target;
            PreviousPurgedCount = purgedCount;
        }

        public void ForgetTurn()
        {
            _chainCards.Clear();
            RememberPrevious(null, null, 0);
        }
    }
}
