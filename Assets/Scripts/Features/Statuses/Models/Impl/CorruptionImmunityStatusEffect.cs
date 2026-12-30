using ToriStudio.MemoryRogue.Foundation.Specs;

namespace ToriStudio.MemoryRogue.Features.Statuses
{
    /// <summary>
    /// データ破損（回復反転）を受け付けない、生まれつきの性質。
    /// </summary>
    [SpecId("CorruptionImmunity", "無効/データ破損無効")]
    public class CorruptionImmunityStatusEffect : StatusEffectBase
    {
        public const string EffectId = "CorruptionImmunity";

        public override string Id => EffectId;

        public override bool IsTrait => true;

        public CorruptionImmunityStatusEffect() : base(0)
        {
        }

        public override bool BlocksStatusEffect(IStatusEffect incoming)
        {
            return incoming.Id == HealReversalStatusEffect.EffectId;
        }
    }
}
