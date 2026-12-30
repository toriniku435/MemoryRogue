using System.Collections.Generic;
using ToriStudio.MemoryRogue.Features.Statuses;
using ToriStudio.MemoryRogue.Foundation.Specs;

namespace ToriStudio.MemoryRogue.Features.Cards
{
    /// <summary>
    /// 次の自分のターンから _turns ターンの間、手札を1つも引けなくする（バッファオーバーフローの代償）。
    /// 続けて使うと足し合わさる。
    /// </summary>
    [SpecId("BufferLock", "自分の状態/バッファロック")]
    public sealed class BufferLockCardEffect : SelfStatusCardEffectBase
    {
        private readonly int _turns;

        public BufferLockCardEffect([SpecInt("ターン数", Min = 1, Default = 1)] int turns)
        {
            _turns = turns;
        }

        protected override IStatusEffect CreateStatusEffect() => new BufferLockStatusEffect(_turns);

        public override void AddDescriptionValues(IDictionary<string, object> values)
        {
            values["lockTurns"] = _turns;
        }
    }
}
