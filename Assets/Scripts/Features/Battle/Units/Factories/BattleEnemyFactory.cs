using System.Collections.Generic;
using UnityEngine;
using ToriStudio.MemoryRogue.Features.Cards;
using ToriStudio.MemoryRogue.Features.Statuses;
using ToriStudio.MemoryRogue.Features.Units;

namespace ToriStudio.MemoryRogue.Features.Battle
{
    /// <summary>
    /// 敵データから、戦闘で使う敵（状態込み）を手前から順に組み立てる。
    /// 画面に出せる数（slotCount）で切り、生成される敵はその空き枠に控えとして置く。
    /// </summary>
    public static class BattleEnemyFactory
    {
        public static EnemyPartyModel CreateParty(
            IReadOnlyList<EnemyData> enemyDataList,
            EnemyStrength strength,
            int slotCount)
        {
            int count = System.Math.Min(enemyDataList.Count, slotCount);
            if (enemyDataList.Count > slotCount)
            {
                Debug.LogError($"敵データ({enemyDataList.Count})に対して敵View({slotCount})が足りません。{count}体で開始します");
            }
            var enemies = Create(enemyDataList, count, strength);

            foreach (var reserve in CreateReserves(enemies, strength))
            {
                if (enemies.Count >= slotCount)
                {
                    Debug.LogError($"生成される敵（{reserve.Data.Id}）を置く敵Viewが足りません");
                    break;
                }
                enemies.Add(reserve);
            }
            return new EnemyPartyModel(enemies);
        }

        public static List<BattleEnemy> Create(
            IReadOnlyList<EnemyData> enemyDataList,
            int count,
            EnemyStrength strength)
        {
            var enemies = new List<BattleEnemy>(count);
            for (int i = 0; i < count; i++)
            {
                // 敵はスタミナを持たない（行動量は EnemyData の行動回数で決まる）
                var status = new UnitStatusModel(strength.ApplyToMaxHp(enemyDataList[i].MaxHp), 0);
                if (strength.AttackBonus > 0)
                {
                    status.StatusEffects.Add(new LayerBoostStatusEffect(strength.AttackBonus));
                }
                foreach (var statusEffect in enemyDataList[i].CreateInitialStatusEffects())
                {
                    status.StatusEffects.Add(statusEffect);
                }
                enemies.Add(new BattleEnemy(enemyDataList[i], status));
            }
            return enemies;
        }

        // 表示の枠も戦闘の始めに決まるので、生成で増やすのではなく、倒れた状態の敵を生成カードごとに1体先に用意しておく
        public static List<BattleEnemy> CreateReserves(IReadOnlyList<BattleEnemy> enemies, EnemyStrength strength)
        {
            var reserves = new List<BattleEnemy>();
            var seen = new HashSet<EnemyData>();
            foreach (var enemy in enemies)
            {
                foreach (var card in enemy.Data.Cards)
                {
                    if (card == null) continue;
                    foreach (var effect in card.Effects)
                    {
                        if (!(effect is SummonEnemyCardEffect summon) || summon.Enemy == null || !seen.Add(summon.Enemy)) continue;

                        int maxHp = System.Math.Max(1, strength.ApplyToMaxHp(summon.Hp));
                        var status = new UnitStatusModel(maxHp, 0);
                        // 生成されるまでは戦場にいないので、倒れた状態で始める（ログ・表示の購読より前なので何も出ない）
                        status.ChangeHp(HpChangeType.TakePiercingDamage, -maxHp);
                        reserves.Add(new BattleEnemy(summon.Enemy, status, isReserve: true));
                    }
                }
            }
            return reserves;
        }
    }
}
