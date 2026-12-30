using ToriStudio.MemoryRogue.Foundation.Specs;

namespace ToriStudio.MemoryRogue.Features.Statuses
{
    /// <summary>
    /// ウイルスとワームに感染しない、生まれつきの性質。付こうとした感染をそのまま弾く。
    /// </summary>
    [SpecId("VirusImmunity", "無効/ウイルス無効")]
    public class VirusImmunityStatusEffect : StatusEffectBase
    {
        public const string EffectId = "VirusImmunity";

        public override string Id => EffectId;

        public override bool IsTrait => true;

        public VirusImmunityStatusEffect() : base(0)
        {
        }

        public override bool BlocksStatusEffect(IStatusEffect incoming)
        {
            return incoming.Id == PoisonStatusEffect.EffectId || incoming.Id == WormStatusEffect.EffectId;
        }
    }
}
