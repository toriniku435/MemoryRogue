using System.Collections.Generic;
using ToriStudio.MemoryRogue.Features.Units;
using ToriStudio.MemoryRogue.Foundation.Specs;

namespace ToriStudio.MemoryRogue.Features.Cards
{
    [SpecId("BasicAttack", "攻撃/通常攻撃")]
    /// <summary>
    /// 決まった量のダメージを与える。
    /// </summary>
    public sealed class BasicAttackCardEffect : AttackCardEffectBase
    {
        private readonly int _damage;

        public BasicAttackCardEffect([SpecInt("ダメージ", Min = 0)] int damage)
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
