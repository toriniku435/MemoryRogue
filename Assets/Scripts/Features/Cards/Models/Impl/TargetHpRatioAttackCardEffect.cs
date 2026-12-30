using System;
using System.Collections.Generic;
using ToriStudio.MemoryRogue.Features.Units;
using ToriStudio.MemoryRogue.Foundation.Specs;

namespace ToriStudio.MemoryRogue.Features.Cards
{
    /// <summary>
    /// 対象の今のHPの _percent % のダメージ（端数切り捨て、HPが残っていれば最低1）。相手が元気なほど大きく削る（敵専用）。
    /// </summary>
    [SpecId("TargetHpRatioAttack", "攻撃/対象のHP割合で攻撃")]
    public sealed class TargetHpRatioAttackCardEffect : AttackCardEffectBase
    {
        private readonly int _percent;

        public TargetHpRatioAttackCardEffect([SpecInt("対象のHPに対する割合(%)", Min = 0, Max = 100, Default = 20)] int percent)
        {
            _percent = percent;
        }

        protected override int CalculateDamage(UnitStatusModel user, UnitStatusModel target)
        {
            if (target.CurrentHp <= 0 || _percent <= 0) return 0;
            return Math.Max(1, (int)((long)target.CurrentHp * _percent / 100));
        }

        public override void AddDescriptionValues(IDictionary<string, object> values)
        {
            values["targetHpPercent"] = _percent;
        }
    }
}
