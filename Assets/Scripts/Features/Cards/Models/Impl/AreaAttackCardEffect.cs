using System.Collections.Generic;
using ToriStudio.MemoryRogue.Features.Units;
using ToriStudio.MemoryRogue.Foundation.Specs;

namespace ToriStudio.MemoryRogue.Features.Cards
{
    /// <summary>
    /// 相手全員への攻撃。1体ずつ別々に当たるので、強化は当たる相手ごとに乗り、ブロックもそれぞれが受け止める。
    /// </summary>
    [SpecId("AreaAttack", "攻撃/全体攻撃")]
    public sealed class AreaAttackCardEffect : AttackCardEffectBase
    {
        private readonly int _damage;

        public override bool TargetsAllOpponents => true;

        public AreaAttackCardEffect([SpecInt("ダメージ", Min = 0)] int damage)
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
