using System.Collections.Generic;
using ToriStudio.MemoryRogue.Features.Units;
using ToriStudio.MemoryRogue.Foundation.Specs;

namespace ToriStudio.MemoryRogue.Features.Cards
{
    [SpecId("BasicStrength", "強化/通常強化")]
    /// <summary>
    /// 決まった量の強化を使用者に付ける。
    /// </summary>
    public sealed class BasicStrengthCardEffect : StrengthCardEffectBase
    {
        private readonly int _strengthAmount;

        public BasicStrengthCardEffect([SpecInt("強化量", Min = 0)] int strengthAmount)
        {
            _strengthAmount = strengthAmount;
        }

        protected override int CalculateStrengthAmount(UnitStatusModel user, UnitStatusModel target)
        {
            return _strengthAmount;
        }

        public override void AddDescriptionValues(IDictionary<string, object> values)
        {
            values["strength"] = _strengthAmount;
        }
    }
}
