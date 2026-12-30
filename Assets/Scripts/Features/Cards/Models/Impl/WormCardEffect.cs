using System.Collections.Generic;
using ToriStudio.MemoryRogue.Features.Statuses;
using ToriStudio.MemoryRogue.Features.Units;
using ToriStudio.MemoryRogue.Foundation.Specs;

namespace ToriStudio.MemoryRogue.Features.Cards
{
    /// <summary>
    /// 毎ターン終了時に _wormAmount + 相手のブロックの半分のダメージを与えるワームに感染させる。
    /// </summary>
    [SpecId("Worm", "ウイルス/ワーム")]
    public sealed class WormCardEffect : PoisonCardEffectBase
    {
        private readonly int _wormAmount;

        public WormCardEffect([SpecInt("ワーム量", Min = 0)] int wormAmount)
        {
            _wormAmount = wormAmount;
        }

        protected override int CalculatePoisonAmount(UnitStatusModel user, UnitStatusModel target) => _wormAmount;

        protected override IStatusEffect CreatePoisonEffect(int amount) => new WormStatusEffect(amount);

        public override void AddDescriptionValues(IDictionary<string, object> values)
        {
            values["worm"] = _wormAmount;
        }
    }
}
