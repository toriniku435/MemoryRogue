using System.Collections.Generic;
using ToriStudio.MemoryRogue.Features.Statuses;
using ToriStudio.MemoryRogue.Foundation.Specs;

namespace ToriStudio.MemoryRogue.Features.Cards
{
    /// <summary>
    /// 次の自分のターンから _turns ターンの間、引く手札を _amount 減らす（大きな効果の代償に添える）。
    /// </summary>
    [SpecId("HandSizeDown", "自分の状態/バッファ減少")]
    public sealed class HandSizeDownCardEffect : SelfStatusCardEffectBase
    {
        private readonly int _turns;
        private readonly int _amount;

        public HandSizeDownCardEffect(
            [SpecInt("ターン数", Min = 1, Default = 1)] int turns,
            [SpecInt("減らす数", Min = 0)] int amount)
        {
            _turns = turns;
            _amount = amount;
        }

        protected override IStatusEffect CreateStatusEffect() => new HandSizeDownStatusEffect(_turns, _amount);

        public override void AddDescriptionValues(IDictionary<string, object> values)
        {
            values["handDownTurns"] = _turns;
            values["handDownAmount"] = _amount;
        }
    }
}
