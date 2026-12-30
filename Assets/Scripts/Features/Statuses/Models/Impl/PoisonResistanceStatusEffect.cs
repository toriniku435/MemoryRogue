using System;
using ToriStudio.MemoryRogue.Foundation.Specs;

namespace ToriStudio.MemoryRogue.Features.Statuses
{
    /// <summary>
    /// 受ける毒ダメージを Value 分だけ軽減する、生まれつきの性質。TakePoisonDamage だけを見るので、攻撃には関与しない。
    /// </summary>
    [SpecId("PoisonResistance", "耐性/ウイルス耐性")]
    public class PoisonResistanceStatusEffect : StatusEffectBase
    {
        public const string EffectId = "PoisonResistance";

        public override string Id => EffectId;

        public override bool IsTrait => true;

        public PoisonResistanceStatusEffect([SpecInt(
            "耐性値",
            Min = 1,
            Default = 1)] int resistanceValue) : base(resistanceValue)
        {
        }

        // value はHP変動量なので毒ダメージはマイナス
        public override int OnHpChange(HpChangeType type, int value)
        {
            if (type != HpChangeType.TakePoisonDamage) return value;
            if (value >= 0) return value;

            return Math.Min(value + Value, 0);
        }
    }
}
