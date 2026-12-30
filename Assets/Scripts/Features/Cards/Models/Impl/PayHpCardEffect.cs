using System;
using System.Collections.Generic;
using ToriStudio.MemoryRogue.Features.Statuses;
using ToriStudio.MemoryRogue.Features.Units;
using ToriStudio.MemoryRogue.Foundation.Specs;

namespace ToriStudio.MemoryRogue.Features.Cards
{
    /// <summary>
    /// 代償として、使用者が自分のHPを払う。代償で倒れないよう1より下がらず、ブロックや耐性では減らせない。
    /// </summary>
    [SpecId("PayHp", "コスト/HPを払う")]
    public sealed class PayHpCardEffect : CardEffectBase
    {
        private readonly int _amount;

        public override bool TargetsOpponent => false;

        public PayHpCardEffect([SpecInt("払うHP", Min = 0)] int amount)
        {
            _amount = amount;
        }

        protected override void OnExecute(UnitStatusModel user, UnitStatusModel target)
        {
            int payable = Math.Min(_amount, user.CurrentHp - 1);
            if (payable <= 0) return;

            user.ChangeHp(HpChangeType.PayHp, -payable);
        }

        public override void AddDescriptionValues(IDictionary<string, object> values)
        {
            values["hpCost"] = _amount;
        }
    }
}
