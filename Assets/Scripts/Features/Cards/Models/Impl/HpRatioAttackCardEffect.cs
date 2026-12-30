using System.Collections.Generic;
using ToriStudio.MemoryRogue.Features.Units;
using ToriStudio.MemoryRogue.Foundation.Specs;

namespace ToriStudio.MemoryRogue.Features.Cards
{
    /// <summary>
    /// 使用者の今のHPの _percent % のダメージ（端数は切り捨て）。
    /// </summary>
    [SpecId("HpRatioAttack", "攻撃/自分のHP割合で攻撃")]
    public sealed class HpRatioAttackCardEffect : AttackCardEffectBase
    {
        private readonly int _percent;

        public HpRatioAttackCardEffect([SpecInt("自分のHPに対する割合(%)", Min = 0)] int percent)
        {
            _percent = percent;
        }

        protected override int CalculateDamage(UnitStatusModel user, UnitStatusModel target)
        {
            return user.CurrentHp * _percent / 100;
        }

        public override void AddDescriptionValues(IDictionary<string, object> values)
        {
            values["damagePercent"] = _percent;
        }
    }
}
