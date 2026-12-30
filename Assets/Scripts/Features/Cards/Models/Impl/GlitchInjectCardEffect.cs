using System.Collections.Generic;
using ToriStudio.MemoryRogue.Features.Statuses;
using ToriStudio.MemoryRogue.Foundation.Specs;

namespace ToriStudio.MemoryRogue.Features.Cards
{
    /// <summary>
    /// 相手の次のターンから _turns ターンの間、相手が行動するたびに _percent % の確率で _interruptCard（自滅の行動）を割り込ませる。
    /// </summary>
    [SpecId("GlitchInject", "相手の状態/グリッチ注入")]
    public sealed class GlitchInjectCardEffect : OpponentStatusCardEffectBase
    {
        private readonly int _turns;
        private readonly int _percent;
        private readonly CardData _interruptCard;

        public GlitchInjectCardEffect(
            [SpecInt("ターン数", Min = 1, Default = 2)] int turns,
            [SpecInt("グリッチ確率(%)", Min = 0, Max = 100, Default = 50)] int percent,
            [SpecAsset("割り込むコマンド")] CardData interruptCard)
        {
            _turns = turns;
            _percent = percent;
            _interruptCard = interruptCard;
        }

        protected override IStatusEffect CreateStatusEffect() => new GlitchStatusEffect(
            _turns,
            _percent,
            _interruptCard);

        public override void AddDescriptionValues(IDictionary<string, object> values)
        {
            values["glitchTurns"] = _turns;
            values["glitchPercent"] = _percent;
        }
    }
}
