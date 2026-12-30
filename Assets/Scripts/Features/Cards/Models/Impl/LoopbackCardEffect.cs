using System.Collections.Generic;
using ToriStudio.MemoryRogue.Features.Statuses;
using ToriStudio.MemoryRogue.Foundation.Specs;

namespace ToriStudio.MemoryRogue.Features.Cards
{
    /// <summary>
    /// 次に実行するカードを、使用後に捨て札ではなく次のターンの手札へ戻す（ループバック）。
    /// </summary>
    [SpecId("Loopback", "自分の状態/ループバック")]
    public sealed class LoopbackCardEffect : SelfStatusCardEffectBase
    {
        protected override IStatusEffect CreateStatusEffect() => new LoopbackStatusEffect();

        public override void AddDescriptionValues(IDictionary<string, object> values)
        {
        }
    }
}
