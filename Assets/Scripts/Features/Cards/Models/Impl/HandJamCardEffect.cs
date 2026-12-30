using System.Collections.Generic;
using ToriStudio.MemoryRogue.Features.Statuses;
using ToriStudio.MemoryRogue.Foundation.Specs;

namespace ToriStudio.MemoryRogue.Features.Cards
{
    /// <summary>
    /// 相手の次のターンから _turns ターンの間、相手が引く手札を _amount 減らす（敵のキーロガーなど）。
    /// 自分に付ける代償の HandSizeDownCardEffect と同じ状態効果を、相手に付ける。
    /// </summary>
    [SpecId("HandJam", "相手の状態/バッファ減少（敵用）")]
    public sealed class HandJamCardEffect : OpponentStatusCardEffectBase
    {
        private readonly int _turns;
        private readonly int _amount;

        public HandJamCardEffect(
            [SpecInt("ターン数", Min = 1, Default = 1)] int turns,
            [SpecInt("減らす数", Min = 1, Default = 1)] int amount)
        {
            _turns = turns;
            _amount = amount;
        }

        protected override IStatusEffect CreateStatusEffect() => new HandSizeDownStatusEffect(_turns, _amount);

        public override void AddDescriptionValues(IDictionary<string, object> values)
        {
            values["jamTurns"] = _turns;
            values["jamAmount"] = _amount;
        }
    }
}
