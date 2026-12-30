using System;
using System.Collections.Generic;
using ToriStudio.MemoryRogue.Features.Units;
using ToriStudio.MemoryRogue.Foundation.Specs;

namespace ToriStudio.MemoryRogue.Features.Cards
{
    /// <summary>
    /// 手札を _purgeCount 個までパージし、パージした数 × _healPerPurge だけHPを回復する（デフラグ）。
    /// どれをパージするかは積むときにプレイヤーが選ぶ（IHandPurgeCardEffect）。
    /// </summary>
    [SpecId("PurgeHeal", "回復/パージ数で回復")]
    public sealed class PurgeHealCardEffect : HealCardEffectBase, IHandPurgeCardEffect
    {
        private readonly int _purgeCount;
        private readonly int _healPerPurge;

        public int HandPurgeCount => _purgeCount;

        public PurgeHealCardEffect(
            [SpecInt("パージできる数", Min = 1, Default = 2)] int purgeCount,
            [SpecInt("パージ1個あたりの回復量", Min = 0, Default = 15)] int healPerPurge)
        {
            _purgeCount = purgeCount;
            _healPerPurge = healPerPurge;
        }

        // 事情の分からない場面（敵が使うなど）では、上限までパージしたものとして回復する
        protected override int CalculateHealAmount(
            UnitStatusModel user,
            UnitStatusModel target) => _healPerPurge * _purgeCount;

        public void ExecuteWithPurged(UnitStatusModel user, UnitStatusModel target, int purgedCount)
        {
            int purged = Math.Max(0, Math.Min(purgedCount, _purgeCount));
            Heal(user, _healPerPurge * purged);
        }

        public override void AddDescriptionValues(IDictionary<string, object> values)
        {
            values["healPurge"] = _purgeCount;
            values["healPerPurge"] = _healPerPurge;
        }
    }
}
