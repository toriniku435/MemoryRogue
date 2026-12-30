namespace ToriStudio.MemoryRogue.Features.Statuses
{
    /// <summary>
    /// 残りターンの間、行動できなくする（1ターンに行動できる回数を 0 にする）。
    /// </summary>
    public class StunStatusEffect : TimedStatusEffectBase
    {
        public const string EffectId = "Stun";

        public override string Id => EffectId;

        public StunStatusEffect(int turns) : base(turns, 0)
        {
        }

        public override int OnStatLimit(StatLimitType type, int value)
        {
            if (type != StatLimitType.ActionCount) return value;

            return 0;
        }
    }
}
