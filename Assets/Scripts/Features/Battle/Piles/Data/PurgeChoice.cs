using ToriStudio.MemoryRogue.Features.Cards;
using ToriStudio.MemoryRogue.Features.Units;

namespace ToriStudio.MemoryRogue.Features.Battle
{
    /// <summary>
    /// パージする手札を選んでいる最中のカード、選んである対象、何個までパージできるか。
    /// 選び始めるたびに作り直すので、同じカードで選び直しても別の選択として通知される。
    /// </summary>
    public sealed class PurgeChoice
    {
        public CardData Card { get; }
        public UnitStatusModel Target { get; }
        public int Capacity { get; }

        public PurgeChoice(CardData card, UnitStatusModel target, int capacity)
        {
            Card = card;
            Target = target;
            Capacity = capacity;
        }
    }
}
