using System.Collections.Generic;
using ToriStudio.MemoryRogue.Features.Units;
using ToriStudio.MemoryRogue.Foundation.Specs;

namespace ToriStudio.MemoryRogue.Features.Cards
{
    /// <summary>
    /// 使用者の今のHPの _percent % のブロック（端数は切り捨て）。
    /// </summary>
    [SpecId("HpRatioBlock", "ブロック/自分のHP割合でブロック")]
    public sealed class HpRatioBlockCardEffect : BlockCardEffectBase
    {
        private readonly int _percent;

        public HpRatioBlockCardEffect([SpecInt("自分のHPに対する割合(%)", Min = 0)] int percent)
        {
            _percent = percent;
        }

        protected override int CalculateBlockAmount(UnitStatusModel user, UnitStatusModel target)
        {
            return user.CurrentHp * _percent / 100;
        }

        public override void AddDescriptionValues(IDictionary<string, object> values)
        {
            values["blockPercent"] = _percent;
        }
    }
}
