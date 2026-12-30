using System.Collections.Generic;
using ToriStudio.MemoryRogue.Features.Units;
using ToriStudio.MemoryRogue.Foundation.Specs;

namespace ToriStudio.MemoryRogue.Features.Cards
{
    [SpecId("BasicBlock", "ブロック/通常ブロック")]
    /// <summary>
    /// 決まった量のブロックを得る。
    /// </summary>
    public sealed class BasicBlockCardEffect : BlockCardEffectBase
    {
        private readonly int _blockAmount;

        public BasicBlockCardEffect([SpecInt("ブロック量", Min = 0)] int blockAmount)
        {
            _blockAmount = blockAmount;
        }

        protected override int CalculateBlockAmount(UnitStatusModel user, UnitStatusModel target)
        {
            return _blockAmount;
        }

        public override void AddDescriptionValues(IDictionary<string, object> values)
        {
            values["block"] = _blockAmount;
        }
    }
}
