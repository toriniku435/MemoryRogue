using System.Collections.Generic;
using ToriStudio.MemoryRogue.Features.Cards;
using ToriStudio.MemoryRogue.Features.Units;

namespace ToriStudio.MemoryRogue.Features.Battle
{
    /// <summary>
    /// 実行リストに積まれたカード1枚分（どのカードを誰に撃つかと、預かったパージ分）。
    /// 自分に効くカードも対象にはプレイヤー自身が入るので、Target が null になることはない
    /// </summary>
    public sealed class QueuedCard
    {
        private static readonly CardData[] NoCards = new CardData[0];

        public CardData Card { get; }
        public UnitStatusModel Target { get; }

        // 積んだ時点で手札から抜いて預かり、実行したらパージ、戻したら手札へ返す
        public IReadOnlyList<CardData> PurgeCards { get; }

        public QueuedCard(CardData card, UnitStatusModel target, IReadOnlyList<CardData> purgeCards = null)
        {
            Card = card;
            Target = target;
            PurgeCards = purgeCards ?? NoCards;
        }
    }
}
