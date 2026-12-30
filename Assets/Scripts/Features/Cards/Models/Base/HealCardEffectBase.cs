using ToriStudio.MemoryRogue.Features.Statuses;
using ToriStudio.MemoryRogue.Features.Units;

namespace ToriStudio.MemoryRogue.Features.Cards
{
    /// <summary>
    /// 回復の効果の基底。その場で1回だけ使用者のHPを戻す（ターンをまたいで効き続けるものは RegenerationCardEffectBase）。
    /// </summary>
    public abstract class HealCardEffectBase : CardEffectBase
    {
        public override bool TargetsOpponent => false;

        protected override void OnExecute(UnitStatusModel user, UnitStatusModel target)
        {
            Heal(user, CalculateHealAmount(user, target));
        }

        // 実行時の事情で量が決まる効果もここを通す
        protected void Heal(UnitStatusModel user, int baseHealAmount)
        {
            if (baseHealAmount <= 0) return;

            var healAmount = user.StatusEffects.CalculateDealtValue(DealtValueType.Heal, baseHealAmount);
            if (healAmount > 0)
            {
                // ChangeHp は符号で方向が決まるので、回復はプラスで渡す（最大HPでの頭打ちはモデルが見る）
                user.ChangeHp(HpChangeType.Heal, healAmount);
            }
        }

        protected abstract int CalculateHealAmount(UnitStatusModel user, UnitStatusModel target);
    }
}
