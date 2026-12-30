using System.Collections.Generic;
using ToriStudio.MemoryRogue.Features.Statuses;
using ToriStudio.MemoryRogue.Features.Units;
using ToriStudio.MemoryRogue.Foundation.Specs;

namespace ToriStudio.MemoryRogue.Features.Cards
{
    /// <summary>
    /// 相手のブロックをすべて解除する。ダメージは与えない（バイパス）。
    /// </summary>
    [SpecId("BlockBreak", "妨害/ブロック解除")]
    public sealed class BlockBreakCardEffect : CardEffectBase
    {
        public override bool TargetsOpponent => true;

        protected override void OnExecute(UnitStatusModel user, UnitStatusModel target)
        {
            target.StatusEffects.Remove(effect => effect is BlockStatusEffect);
        }

        public override void AddDescriptionValues(IDictionary<string, object> values)
        {
        }
    }
}
