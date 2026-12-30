using System.Collections.Generic;
using ToriStudio.MemoryRogue.Features.Units;
using ToriStudio.MemoryRogue.Foundation.Specs;

namespace ToriStudio.MemoryRogue.Features.Cards
{
    /// <summary>
    /// _chancePercent % の確率で _damage のダメージ。外れたら何も起きない（ブルートフォース）。
    /// </summary>
    [SpecId("ChanceAttack", "攻撃/確率で攻撃")]
    public sealed class ChanceAttackCardEffect : AttackCardEffectBase, IRandomCardEffect
    {
        private readonly int _chancePercent;
        private readonly int _damage;

        public ChanceAttackCardEffect(
            [SpecInt("確率(%)", Min = 0, Max = 100, Default = 50)] int chancePercent,
            [SpecInt("ダメージ", Min = 0, Default = 30)] int damage)
        {
            _chancePercent = chancePercent;
            _damage = damage;
        }

        // 当たりは ExecuteWithRandom が引く
        protected override int CalculateDamage(UnitStatusModel user, UnitStatusModel target) => 0;

        public void ExecuteWithRandom(UnitStatusModel user, UnitStatusModel target, System.Random random)
        {
            DealDamage(user, target, random.Next(100) < _chancePercent ? _damage : 0);
        }

        public override void AddDescriptionValues(IDictionary<string, object> values)
        {
            values["chancePercent"] = _chancePercent;
            values["chanceDamage"] = _damage;
        }
    }
}
