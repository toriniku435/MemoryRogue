namespace ToriStudio.MemoryRogue.Features.Statuses
{
    /// <summary>
    /// 残りターンの間、ターン開始時に引く手札を Amount 増やす。
    /// </summary>
    public class HandSizeUpStatusEffect : TimedStatusEffectBase
    {
        public const string EffectId = "HandSizeUp";

        public override string Id => EffectId;

        public HandSizeUpStatusEffect(int turns, int amount) : base(turns, amount)
        {
        }

        public override int OnStatLimit(StatLimitType type, int value)
        {
            if (type != StatLimitType.HandSize) return value;

            return value + Amount;
        }
    }
}
