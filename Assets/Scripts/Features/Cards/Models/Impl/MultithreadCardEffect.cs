using System.Collections.Generic;
using ToriStudio.MemoryRogue.Features.Statuses;
using ToriStudio.MemoryRogue.Foundation.Specs;

namespace ToriStudio.MemoryRogue.Features.Cards
{
    /// <summary>
    /// 次に実行するカードを _repeat 回実行する。代わりにそのカードはパージされる（マルチスレッド）。
    /// </summary>
    [SpecId("Multithread", "自分の状態/マルチスレッド")]
    public sealed class MultithreadCardEffect : SelfStatusCardEffectBase
    {
        private readonly int _repeat;

        public MultithreadCardEffect([SpecInt("実行回数", Min = 2, Default = 3)] int repeat)
        {
            _repeat = repeat;
        }

        protected override IStatusEffect CreateStatusEffect() => new MultithreadStatusEffect(_repeat);

        public override void AddDescriptionValues(IDictionary<string, object> values)
        {
            values["repeat"] = _repeat;
        }
    }
}
