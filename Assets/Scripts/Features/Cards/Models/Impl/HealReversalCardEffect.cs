using System.Collections.Generic;
using ToriStudio.MemoryRogue.Features.Statuses;
using ToriStudio.MemoryRogue.Foundation.Specs;

namespace ToriStudio.MemoryRogue.Features.Cards
{
    /// <summary>
    /// 相手の次のターンから _turns ターンの間、相手が受ける回復をダメージに反転する。
    /// </summary>
    [SpecId("HealReversal", "相手の状態/回復反転")]
    public sealed class HealReversalCardEffect : OpponentStatusCardEffectBase
    {
        private readonly int _turns;

        public HealReversalCardEffect([SpecInt("ターン数", Min = 1, Default = 1)] int turns)
        {
            _turns = turns;
        }

        protected override IStatusEffect CreateStatusEffect() => new HealReversalStatusEffect(_turns);

        public override void AddDescriptionValues(IDictionary<string, object> values)
        {
            values["reversalTurns"] = _turns;
        }
    }
}
