using System;
using System.Collections.Generic;
using ToriStudio.MemoryRogue.Features.Units;
using ToriStudio.MemoryRogue.Foundation.Specs;

namespace ToriStudio.MemoryRogue.Features.Cards
{
    /// <summary>
    /// 手札を _purgeCount 個までパージし、パージした数 × _damagePerPurge のダメージを与える（ガベージコレクション）。
    /// どれをパージするかは積むときにプレイヤーが選ぶ（IHandPurgeCardEffect）。
    /// </summary>
    [SpecId("OverflowAttack", "攻撃/パージ数で攻撃")]
    public sealed class OverflowAttackCardEffect : AttackCardEffectBase, IHandPurgeCardEffect
    {
        private readonly int _purgeCount;
        private readonly int _damagePerPurge;

        public int HandPurgeCount => _purgeCount;

        public OverflowAttackCardEffect(
            [SpecInt("パージできる数", Min = 1, Default = 2)] int purgeCount,
            [SpecInt("パージ1個あたりのダメージ", Min = 0, Default = 25)] int damagePerPurge)
        {
            _purgeCount = purgeCount;
            _damagePerPurge = damagePerPurge;
        }

        // 事情の分からない場面（敵が使うなど）では、上限までパージしたものとして撃つ
        protected override int CalculateDamage(
            UnitStatusModel user,
            UnitStatusModel target) => _damagePerPurge * _purgeCount;

        public void ExecuteWithPurged(UnitStatusModel user, UnitStatusModel target, int purgedCount)
        {
            int purged = Math.Max(0, Math.Min(purgedCount, _purgeCount));
            DealDamage(user, target, _damagePerPurge * purged);
        }

        public override void AddDescriptionValues(IDictionary<string, object> values)
        {
            values["handPurge"] = _purgeCount;
            values["damagePerPurge"] = _damagePerPurge;
        }
    }
}
