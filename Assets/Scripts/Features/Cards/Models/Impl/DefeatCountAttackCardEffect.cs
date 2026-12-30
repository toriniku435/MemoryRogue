using System.Collections.Generic;
using ToriStudio.MemoryRogue.Features.Units;
using ToriStudio.MemoryRogue.Foundation.Specs;

namespace ToriStudio.MemoryRogue.Features.Cards
{
    /// <summary>
    /// _damage のダメージに、この戦闘で倒した敵の数 × _damagePerDefeat を足す（フォレンジック）。
    /// 召喚で何度も出てくる敵は、倒すたびに数える。事情の分からない場面（敵が使う）では追加は無し。
    /// </summary>
    [SpecId("DefeatCountAttack", "攻撃/撃破数で攻撃")]
    public sealed class DefeatCountAttackCardEffect : AttackCardEffectBase, IExecutionContextCardEffect
    {
        private readonly int _damage;
        private readonly int _damagePerDefeat;

        public DefeatCountAttackCardEffect(
            [SpecInt("ダメージ", Min = 0, Default = 6)] int damage,
            [SpecInt("撃破1体あたりの追加ダメージ", Min = 0, Default = 10)] int damagePerDefeat)
        {
            _damage = damage;
            _damagePerDefeat = damagePerDefeat;
        }

        protected override int CalculateDamage(UnitStatusModel user, UnitStatusModel target) => _damage;

        public void ExecuteWithContext(UnitStatusModel user, UnitStatusModel target, CardExecutionContext context)
        {
            DealDamage(user, target, _damage + _damagePerDefeat * context.DefeatedEnemyCount);
        }

        public override void AddDescriptionValues(IDictionary<string, object> values)
        {
            values["forensicsDamage"] = _damage;
            values["forensicsPerDefeat"] = _damagePerDefeat;
        }
    }
}
