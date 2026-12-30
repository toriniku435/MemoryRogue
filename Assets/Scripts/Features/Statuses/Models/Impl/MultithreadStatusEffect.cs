namespace ToriStudio.MemoryRogue.Features.Statuses
{
    /// <summary>
    /// 次に実行するカードを Value 回実行し、そのカードはパージする。
    /// 足すと際限なく増えるので、重ねがけは回数の大きい方を残す。
    /// </summary>
    public class MultithreadStatusEffect : NextCardStatusEffectBase
    {
        public const string EffectId = "Multithread";

        public override string Id => EffectId;

        public MultithreadStatusEffect(int repeat) : base(repeat)
        {
        }

        public override int OnStatLimit(StatLimitType type, int value)
        {
            if (!IsArmed || type != StatLimitType.CardRepeat) return value;

            return value > Value ? value : Value;
        }

        public override CardDestination OnCardDestination(CardDestination destination)
        {
            return IsArmed ? CardDestination.Purge : destination;
        }
    }
}
