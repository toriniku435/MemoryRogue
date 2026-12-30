using ToriStudio.MemoryRogue.Features.Statuses;
using ToriStudio.MemoryRogue.Features.Units;

namespace ToriStudio.MemoryRogue.Features.Cards
{
    /// <summary>
    /// リジェネの効果の基底。その場では回復せず、ターン終了ごとに効く再生を使用者に付ける。
    /// </summary>
    public abstract class RegenerationCardEffectBase : CardEffectBase
    {
        public override bool TargetsOpponent => false;

        protected override void OnExecute(UnitStatusModel user, UnitStatusModel target)
        {
            var baseRegenerationAmount = CalculateRegenerationAmount(user, target);
            if (baseRegenerationAmount <= 0) return;

            var regenerationAmount = user.StatusEffects.CalculateDealtValue(
                DealtValueType.Regeneration,
                baseRegenerationAmount);
            if (regenerationAmount > 0)
            {
                user.StatusEffects.Add(new RegenerationStatusEffect(regenerationAmount));
            }
        }

        protected abstract int CalculateRegenerationAmount(UnitStatusModel user, UnitStatusModel target);
    }
}
