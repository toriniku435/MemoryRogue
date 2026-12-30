using ToriStudio.MemoryRogue.Foundation.Specs;

namespace ToriStudio.MemoryRogue.Features.Statuses
{
    /// <summary>
    /// 即死（HpChangeType.InstantKill）を 0 にする、生まれつきの性質。
    /// </summary>
    [SpecId("KillImmunity", "無効/即死無効")]
    public class KillImmunityStatusEffect : StatusEffectBase
    {
        public const string EffectId = "KillImmunity";

        public override string Id => EffectId;

        public override bool IsTrait => true;

        public KillImmunityStatusEffect() : base(0)
        {
        }

        public override int OnHpChange(HpChangeType type, int value)
        {
            return type == HpChangeType.InstantKill ? 0 : value;
        }
    }
}
