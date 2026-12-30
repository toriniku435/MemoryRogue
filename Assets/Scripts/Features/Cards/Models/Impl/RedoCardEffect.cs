using System.Collections.Generic;
using ToriStudio.MemoryRogue.Features.Units;
using ToriStudio.MemoryRogue.Foundation.Specs;

namespace ToriStudio.MemoryRogue.Features.Cards
{
    /// <summary>
    /// 一つ前に実行したカードと同じ効果をもう一度出す（リドゥ）。何を繰り返すかは実行する側（CardHistoryModel）が覚えていて、
    /// このカードを見つけたら代わりにそれを実行する。この効果そのものは何もしない。
    /// </summary>
    [SpecId("Redo", "特殊/リドゥ")]
    public sealed class RedoCardEffect : CardEffectBase
    {
        // 繰り返すカードの対象に向ける
        public override bool TargetsOpponent => false;

        protected override void OnExecute(UnitStatusModel user, UnitStatusModel target)
        {
        }

        public override void AddDescriptionValues(IDictionary<string, object> values)
        {
        }
    }
}
