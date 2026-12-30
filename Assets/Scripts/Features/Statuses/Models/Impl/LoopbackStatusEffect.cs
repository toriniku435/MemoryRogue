namespace ToriStudio.MemoryRogue.Features.Statuses
{
    /// <summary>
    /// 次に実行するカードを、捨て札ではなく次のターンの手札へ戻す。パージされるカードは戻さない（パージの方が強い）。
    /// </summary>
    public class LoopbackStatusEffect : NextCardStatusEffectBase
    {
        public const string EffectId = "Loopback";

        public override string Id => EffectId;

        public LoopbackStatusEffect() : base(1)
        {
        }

        public override CardDestination OnCardDestination(CardDestination destination)
        {
            if (!IsArmed || destination != CardDestination.Discard) return destination;

            return CardDestination.ReturnToHand;
        }
    }
}
