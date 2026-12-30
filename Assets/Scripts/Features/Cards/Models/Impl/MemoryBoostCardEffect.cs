using System.Collections.Generic;
using ToriStudio.MemoryRogue.Features.Statuses;
using ToriStudio.MemoryRogue.Foundation.Specs;

namespace ToriStudio.MemoryRogue.Features.Cards
{
    /// <summary>
    /// 次の自分のターンから _turns ターンの間、メモリーの最大値を _amount 増やす。
    /// </summary>
    [SpecId("MemoryBoost", "自分の状態/メモリー増設")]
    public sealed class MemoryBoostCardEffect : SelfStatusCardEffectBase
    {
        private readonly int _turns;
        private readonly int _amount;

        public MemoryBoostCardEffect(
            [SpecInt("ターン数", Min = 1, Default = 1)] int turns,
            [SpecInt("増やすメモリー", Min = 0)] int amount)
        {
            _turns = turns;
            _amount = amount;
        }

        protected override IStatusEffect CreateStatusEffect() => new MemoryBoostStatusEffect(_turns, _amount);

        public override void AddDescriptionValues(IDictionary<string, object> values)
        {
            values["memoryTurns"] = _turns;
            values["memoryAmount"] = _amount;
        }
    }
}
