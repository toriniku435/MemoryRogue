using System.Collections.Generic;
using ToriStudio.MemoryRogue.Features.Statuses;
using ToriStudio.MemoryRogue.Foundation.Specs;

namespace ToriStudio.MemoryRogue.Features.Cards
{
    /// <summary>
    /// 相手の次のターンから _turns ターンの間、行動させない。
    /// </summary>
    [SpecId("Stun", "相手の状態/スタン")]
    public sealed class StunCardEffect : OpponentStatusCardEffectBase
    {
        private readonly int _turns;

        public StunCardEffect([SpecInt("ターン数", Min = 1, Default = 1)] int turns)
        {
            _turns = turns;
        }

        protected override IStatusEffect CreateStatusEffect() => new StunStatusEffect(_turns);

        public override void AddDescriptionValues(IDictionary<string, object> values)
        {
            values["stunTurns"] = _turns;
        }
    }
}
