namespace ToriStudio.MemoryRogue.Features.Statuses
{
    /// <summary>
    /// 残りターンの間、ターン開始時に引く手札を Amount 減らす（大きな効果の代償）。
    /// 増える方とは別の効果なので、両方が付いていれば差し引きになる。
    /// </summary>
    public class HandSizeDownStatusEffect : TimedStatusEffectBase
    {
        public const string EffectId = "HandSizeDown";

        public override string Id => EffectId;

        public HandSizeDownStatusEffect(int turns, int amount) : base(turns, amount)
        {
        }

        public override int OnStatLimit(StatLimitType type, int value)
        {
            if (type != StatLimitType.HandSize) return value;

            return value - Amount;
        }
    }
}
