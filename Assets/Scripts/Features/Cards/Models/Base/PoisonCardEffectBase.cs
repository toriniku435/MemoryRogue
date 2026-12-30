using ToriStudio.MemoryRogue.Features.Statuses;
using ToriStudio.MemoryRogue.Features.Units;

namespace ToriStudio.MemoryRogue.Features.Cards
{
    /// <summary>
    /// ウイルスの効果の基底。対象にウイルス（またはその仲間）を感染させる。
    /// </summary>
    public abstract class PoisonCardEffectBase : CardEffectBase
    {
        public override bool TargetsOpponent => true;

        protected override void OnExecute(UnitStatusModel user, UnitStatusModel target)
        {
            var basePoisonAmount = CalculatePoisonAmount(user, target);
            if (basePoisonAmount <= 0) return;

            var poisonAmount = user.StatusEffects.CalculateDealtValue(DealtValueType.Poison, basePoisonAmount);
            if (poisonAmount > 0)
            {
                target.StatusEffects.Add(CreatePoisonEffect(poisonAmount));
            }
        }

        // ブロックの分だけ重くなるワームなどは、ここを差し替える
        protected virtual IStatusEffect CreatePoisonEffect(int amount) => new PoisonStatusEffect(amount);

        protected abstract int CalculatePoisonAmount(UnitStatusModel user, UnitStatusModel target);
    }
}
