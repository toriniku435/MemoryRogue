using System.Collections.Generic;
using ToriStudio.MemoryRogue.Features.Units;
using ToriStudio.MemoryRogue.Foundation.Specs;

namespace ToriStudio.MemoryRogue.Features.Cards
{
    [SpecId("BasicPoison", "ウイルス/通常ウイルス")]
    /// <summary>
    /// 決まった量のウイルスを感染させる。
    /// </summary>
    public sealed class BasicPoisonCardEffect : PoisonCardEffectBase
    {
        private readonly int _poisonAmount;

        public BasicPoisonCardEffect([SpecInt("ウイルス量", Min = 0)] int poisonAmount)
        {
            _poisonAmount = poisonAmount;
        }

        protected override int CalculatePoisonAmount(UnitStatusModel user, UnitStatusModel target)
        {
            return _poisonAmount;
        }

        public override void AddDescriptionValues(IDictionary<string, object> values)
        {
            values["poison"] = _poisonAmount;
        }
    }
}
