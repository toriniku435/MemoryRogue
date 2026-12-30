using System.Collections.Generic;
using ToriStudio.MemoryRogue.Features.Units;
using ToriStudio.MemoryRogue.Foundation.Specs;

namespace ToriStudio.MemoryRogue.Features.Cards
{
    [SpecId("BasicHeal", "回復/通常回復")]
    /// <summary>
    /// 決まった量だけ使用者のHPを回復する。
    /// </summary>
    public sealed class BasicHealCardEffect : HealCardEffectBase
    {
        private readonly int _healAmount;

        public BasicHealCardEffect([SpecInt("回復量", Min = 0)] int healAmount)
        {
            _healAmount = healAmount;
        }

        protected override int CalculateHealAmount(UnitStatusModel user, UnitStatusModel target)
        {
            return _healAmount;
        }

        public override void AddDescriptionValues(IDictionary<string, object> values)
        {
            values["heal"] = _healAmount;
        }
    }
}
