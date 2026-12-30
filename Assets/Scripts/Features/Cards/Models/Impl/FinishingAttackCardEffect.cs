using System.Collections.Generic;
using ToriStudio.MemoryRogue.Features.Units;
using ToriStudio.MemoryRogue.Foundation.Specs;

namespace ToriStudio.MemoryRogue.Features.Cards
{
    /// <summary>
    /// 決まった量のダメージを与える。相手のHPが最大の半分以下なら、追加ダメージを足す。
    /// </summary>
    [SpecId("FinishingAttack", "攻撃/とどめの一撃")]
    public sealed class FinishingAttackCardEffect : AttackCardEffectBase
    {
        private readonly int _damage;
        private readonly int _additionalDamage;

        public FinishingAttackCardEffect(
            [SpecInt("ダメージ", Min = 0)] int damage,
            [SpecInt("追加ダメージ", Min = 0)] int additionalDamage)
        {
            _damage = damage;
            _additionalDamage = additionalDamage;
        }

        protected override int CalculateDamage(UnitStatusModel user, UnitStatusModel target)
        {
            var damage = _damage;
            bool isTargetHpHalf = target.CurrentHp <= target.MaxHp / 2;
            if (isTargetHpHalf)
            {
                damage += _additionalDamage;
            }
            return damage;
        }

        public override void AddDescriptionValues(IDictionary<string, object> values)
        {
            values["finishDamage"] = _damage;
            values["finishBonus"] = _additionalDamage;
        }
    }
}
