using System.Collections.Generic;
using ToriStudio.MemoryRogue.Features.Units;
using ToriStudio.MemoryRogue.Foundation.Specs;

namespace ToriStudio.MemoryRogue.Features.Cards
{
    [SpecId("BasicRegeneration", "回復/リジェネ")]
    /// <summary>
    /// 決まった量のリジェネを使用者に付ける。
    /// </summary>
    public sealed class BasicRegenerationCardEffect : RegenerationCardEffectBase
    {
        private readonly int _regenerationAmount;

        public BasicRegenerationCardEffect([SpecInt("リジェネ量", Min = 0)] int regenerationAmount)
        {
            _regenerationAmount = regenerationAmount;
        }

        protected override int CalculateRegenerationAmount(UnitStatusModel user, UnitStatusModel target)
        {
            return _regenerationAmount;
        }

        public override void AddDescriptionValues(IDictionary<string, object> values)
        {
            values["regeneration"] = _regenerationAmount;
        }
    }
}
