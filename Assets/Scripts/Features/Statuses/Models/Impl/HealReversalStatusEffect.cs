namespace ToriStudio.MemoryRogue.Features.Statuses
{
    /// <summary>
    /// 残りターンの間、受ける回復をダメージに反転する。その場の回復も再生も同じ Heal を通るので、どちらも反転する。
    /// </summary>
    public class HealReversalStatusEffect : TimedStatusEffectBase
    {
        public const string EffectId = "HealReversal";

        public override string Id => EffectId;

        public HealReversalStatusEffect(int turns) : base(turns, 0)
        {
        }

        public override int OnHpChange(HpChangeType type, int value)
        {
            if (type != HpChangeType.Heal || value <= 0) return value;

            return -value;
        }
    }
}
