using System.Collections.Generic;
using ToriStudio.MemoryRogue.Features.Statuses;
using ToriStudio.MemoryRogue.Features.Units;
using ToriStudio.MemoryRogue.Foundation.Specs;

namespace ToriStudio.MemoryRogue.Features.Cards
{
    /// <summary>
    /// 相手のメモリーを _amount 減らす（敵のメモリーリーク）。敵のターンはプレイヤーのメモリーが回復した後に来るので、
    /// 次のプレイヤーのターンに使えるメモリーが減る。
    /// </summary>
    [SpecId("StaminaDrain", "相手の状態/メモリー吸収（敵用）")]
    public sealed class StaminaDrainCardEffect : CardEffectBase
    {
        private readonly int _amount;

        public override bool TargetsOpponent => true;

        public StaminaDrainCardEffect([SpecInt("減らすメモリー", Min = 0, Default = 2)] int amount)
        {
            _amount = amount;
        }

        protected override void OnExecute(UnitStatusModel user, UnitStatusModel target)
        {
            if (_amount <= 0) return;
            target.ChangeStamina(StaminaChangeType.Consume, -_amount);
        }

        public override void AddDescriptionValues(IDictionary<string, object> values)
        {
            values["memoryDrain"] = _amount;
        }
    }
}
