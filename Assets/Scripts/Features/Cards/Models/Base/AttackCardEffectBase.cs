using ToriStudio.MemoryRogue.Features.Statuses;
using ToriStudio.MemoryRogue.Features.Units;

namespace ToriStudio.MemoryRogue.Features.Cards
{
    /// <summary>
    /// 攻撃の効果の基底。素のダメージを、使用者の強化と対象の割り込み（ブロックなど）を通して与える。
    /// </summary>
    public abstract class AttackCardEffectBase : CardEffectBase
    {
        public override bool TargetsOpponent => true;

        // 貫通攻撃は別の種別で受けさせる
        protected virtual HpChangeType DamageType => HpChangeType.TakeAttackDamage;

        protected override void OnExecute(UnitStatusModel user, UnitStatusModel target)
        {
            DealDamage(user, target, CalculateDamage(user, target));
        }

        // 実行時の事情で素のダメージが決まる効果（パージした数で決まる、など）もここを通す
        protected void DealDamage(UnitStatusModel user, UnitStatusModel target, int baseDamage)
        {
            if (baseDamage <= 0) return;

            // 強化バフなどは使用者側に付くので、使用者に割り込みを通してもらう
            var damage = user.StatusEffects.CalculateDealtValue(DealtValueType.AttackDamage, baseDamage);
            if (damage > 0)
            {
                target.ChangeHp(DamageType, -damage);
            }
        }

        protected abstract int CalculateDamage(UnitStatusModel user, UnitStatusModel target);
    }
}
