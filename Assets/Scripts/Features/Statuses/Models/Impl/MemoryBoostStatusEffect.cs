namespace ToriStudio.MemoryRogue.Features.Statuses
{
    /// <summary>
    /// 残りターンの間、メモリーの最大値を Amount 増やす。
    /// </summary>
    public class MemoryBoostStatusEffect : TimedStatusEffectBase
    {
        public const string EffectId = "MemoryBoost";

        public override string Id => EffectId;

        public MemoryBoostStatusEffect(int turns, int amount) : base(turns, amount)
        {
        }

        public override int OnStatLimit(StatLimitType type, int value)
        {
            if (type != StatLimitType.MaxStamina) return value;

            return value + Amount;
        }
    }
}
