using System.Collections.Generic;
using ToriStudio.MemoryRogue.Features.Units;
using ToriStudio.MemoryRogue.Foundation.Specs;

namespace ToriStudio.MemoryRogue.Features.Cards
{
    /// <summary>
    /// 実行する時点で手札に残っているカードの数 × _damagePerHandCard のダメージ（パイプライン）。
    /// 事情の分からない場面（敵が使う）では、ダメージは無い。
    /// </summary>
    [SpecId("BufferCountAttack", "攻撃/手札の数で攻撃")]
    public sealed class HandCountAttackCardEffect : AttackCardEffectBase, IExecutionContextCardEffect
    {
        private readonly int _damagePerHandCard;

        public HandCountAttackCardEffect([SpecInt("バッファ1個あたりのダメージ", Min = 0, Default = 2)] int damagePerHandCard)
        {
            _damagePerHandCard = damagePerHandCard;
        }

        protected override int CalculateDamage(UnitStatusModel user, UnitStatusModel target) => 0;

        public void ExecuteWithContext(UnitStatusModel user, UnitStatusModel target, CardExecutionContext context)
        {
            DealDamage(user, target, _damagePerHandCard * context.HandCount);
        }

        public override void AddDescriptionValues(IDictionary<string, object> values)
        {
            values["damagePerHandCard"] = _damagePerHandCard;
        }
    }
}
