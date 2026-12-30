using System.Collections.Generic;
using ToriStudio.MemoryRogue.Features.Statuses;
using ToriStudio.MemoryRogue.Foundation.Specs;

namespace ToriStudio.MemoryRogue.Features.Cards
{
    /// <summary>
    /// 次の自分のターンから _turns ターンの間、引く手札を _amount 増やす。
    /// </summary>
    [SpecId("HandSizeUp", "自分の状態/バッファ増加")]
    public sealed class HandSizeUpCardEffect : SelfStatusCardEffectBase
    {
        private readonly int _turns;
        private readonly int _amount;

        public HandSizeUpCardEffect(
            [SpecInt("ターン数", Min = 1, Default = 1)] int turns,
            [SpecInt("増やす数", Min = 0)] int amount)
        {
            _turns = turns;
            _amount = amount;
        }

        protected override IStatusEffect CreateStatusEffect() => new HandSizeUpStatusEffect(_turns, _amount);

        public override void AddDescriptionValues(IDictionary<string, object> values)
        {
            values["handUpTurns"] = _turns;
            values["handUpAmount"] = _amount;
        }
    }
}
