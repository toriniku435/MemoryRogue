using System;
using System.Collections.Generic;
using ToriStudio.MemoryRogue.Features.Units;
using ToriStudio.MemoryRogue.Foundation.Specs;

namespace ToriStudio.MemoryRogue.Features.Cards
{
    /// <summary>
    /// 手札を _purgeCount 個までパージし、パージした数 × _blockPerPurge のブロックを得る（スワップアウト）。
    /// どれをパージするかは積むときにプレイヤーが選ぶ（IHandPurgeCardEffect）。
    /// </summary>
    [SpecId("PurgeBlock", "ブロック/パージ数でブロック")]
    public sealed class PurgeBlockCardEffect : BlockCardEffectBase, IHandPurgeCardEffect
    {
        private readonly int _purgeCount;
        private readonly int _blockPerPurge;

        public int HandPurgeCount => _purgeCount;

        public PurgeBlockCardEffect(
            [SpecInt("パージできる数", Min = 1, Default = 2)] int purgeCount,
            [SpecInt("パージ1個あたりのブロック", Min = 0, Default = 15)] int blockPerPurge)
        {
            _purgeCount = purgeCount;
            _blockPerPurge = blockPerPurge;
        }

        // 事情の分からない場面（敵が使うなど）では、上限までパージしたものとして得る
        protected override int CalculateBlockAmount(
            UnitStatusModel user,
            UnitStatusModel target) => _blockPerPurge * _purgeCount;

        public void ExecuteWithPurged(UnitStatusModel user, UnitStatusModel target, int purgedCount)
        {
            int purged = Math.Max(0, Math.Min(purgedCount, _purgeCount));
            GainBlock(user, _blockPerPurge * purged);
        }

        public override void AddDescriptionValues(IDictionary<string, object> values)
        {
            values["blockPurge"] = _purgeCount;
            values["blockPerPurge"] = _blockPerPurge;
        }
    }
}
