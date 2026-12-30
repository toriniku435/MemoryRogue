using ToriStudio.MemoryRogue.Features.Statuses;
using ToriStudio.MemoryRogue.Features.Units;

namespace ToriStudio.MemoryRogue.Features.Cards
{
    /// <summary>
    /// 強化の効果の基底。与えるダメージに乗る強化を使用者自身に付ける。
    /// </summary>
    public abstract class StrengthCardEffectBase : CardEffectBase
    {
        public override bool TargetsOpponent => false;

        protected override void OnExecute(UnitStatusModel user, UnitStatusModel target)
        {
            var baseStrengthAmount = CalculateStrengthAmount(user, target);
            if (baseStrengthAmount <= 0) return;

            var strengthAmount = user.StatusEffects.CalculateDealtValue(DealtValueType.Strength, baseStrengthAmount);
            if (strengthAmount > 0)
            {
                user.StatusEffects.Add(new StrengthStatusEffect(strengthAmount));
            }
        }

        protected abstract int CalculateStrengthAmount(UnitStatusModel user, UnitStatusModel target);
    }
}
