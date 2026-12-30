using System.Collections.Generic;
using ToriStudio.MemoryRogue.Features.Statuses;
using ToriStudio.MemoryRogue.Features.Units;
using ToriStudio.MemoryRogue.Foundation.Specs;

namespace ToriStudio.MemoryRogue.Features.Cards
{
    /// <summary>
    /// ブロックを貫通する攻撃。
    /// </summary>
    [SpecId("PiercingAttack", "攻撃/貫通攻撃")]
    public sealed class PiercingAttackCardEffect : AttackCardEffectBase
    {
        private readonly int _damage;

        protected override HpChangeType DamageType => HpChangeType.TakePiercingDamage;

        public PiercingAttackCardEffect([SpecInt("ダメージ", Min = 0)] int damage)
        {
            _damage = damage;
        }

        protected override int CalculateDamage(UnitStatusModel user, UnitStatusModel target)
        {
            return _damage;
        }

        public override void AddDescriptionValues(IDictionary<string, object> values)
        {
            values["damage"] = _damage;
        }
    }
}
