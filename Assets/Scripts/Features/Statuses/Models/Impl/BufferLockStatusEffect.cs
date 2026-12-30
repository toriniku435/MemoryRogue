namespace ToriStudio.MemoryRogue.Features.Statuses
{
    /// <summary>
    /// 残りターンの間、ターン開始時に手札を1つも引けなくする（バッファオーバーフローの代償）。
    /// 続けて使えばその次のターンも空になるよう、重ねがけは長い方ではなく足し合わせる。
    /// </summary>
    public class BufferLockStatusEffect : TimedStatusEffectBase
    {
        public const string EffectId = "BufferLock";

        public override string Id => EffectId;

        public BufferLockStatusEffect(int turns) : base(turns, 0)
        {
        }

        public override void OnDuplicated(int value)
        {
            Value += value;
        }

        public override int OnStatLimit(StatLimitType type, int value)
        {
            return type == StatLimitType.DrawCap ? 0 : value;
        }
    }
}
