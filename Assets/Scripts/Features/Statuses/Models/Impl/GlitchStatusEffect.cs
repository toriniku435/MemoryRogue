using ToriStudio.MemoryRogue.Features.Cards;

namespace ToriStudio.MemoryRogue.Features.Statuses
{
    /// <summary>
    /// 残りターンの間、持ち主（敵）が行動するたびに Amount % の確率で InterruptCard（自滅の行動）が割り込む。
    /// 割り込ませるのは戦闘の敵の番（抽選は EnemyActionUseCase）で、ここは確率と割り込むカードを差し出すだけ。
    /// </summary>
    public class GlitchStatusEffect : TimedStatusEffectBase
    {
        public const string EffectId = "Glitch";

        public override string Id => EffectId;

        // 重ねがけでは持続だけが延び、割り込むカードは最初のまま
        public CardData InterruptCard { get; }

        public GlitchStatusEffect(int turns, int percent, CardData interruptCard) : base(turns, percent)
        {
            InterruptCard = interruptCard;
        }
    }
}
