using System.Collections.Generic;
using ToriStudio.MemoryRogue.Features.Units;
using ToriStudio.MemoryRogue.Foundation.Specs;

namespace ToriStudio.MemoryRogue.Features.Cards
{
    /// <summary>
    /// _damage のダメージ。実行する時点で手札が空なら、さらに _bonusDamage を足す（フラッシュ）。
    /// </summary>
    [SpecId("FlushAttack", "攻撃/バッファが空なら追加攻撃")]
    public sealed class FlushAttackCardEffect : AttackCardEffectBase, IExecutionContextCardEffect
    {
        private readonly int _damage;
        private readonly int _bonusDamage;

        public FlushAttackCardEffect(
            [SpecInt("ダメージ", Min = 0, Default = 8)] int damage,
            [SpecInt("追加ダメージ", Min = 0, Default = 16)] int bonusDamage)
        {
            _damage = damage;
            _bonusDamage = bonusDamage;
        }

        // 事情の分からない場面（敵が使う）では、追加は無し
        protected override int CalculateDamage(UnitStatusModel user, UnitStatusModel target) => _damage;

        public void ExecuteWithContext(UnitStatusModel user, UnitStatusModel target, CardExecutionContext context)
        {
            DealDamage(user, target, _damage + (context.HandCount == 0 ? _bonusDamage : 0));
        }

        public override void AddDescriptionValues(IDictionary<string, object> values)
        {
            values["flushDamage"] = _damage;
            values["flushBonus"] = _bonusDamage;
        }
    }
}
