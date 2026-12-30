using System;
using System.Collections.Generic;
using R3;
using ToriStudio.MemoryRogue.Features.Cards;
using ToriStudio.MemoryRogue.Features.Units;

namespace ToriStudio.MemoryRogue.Features.Battle
{
    /// <summary>
    /// 戦闘に出ている敵の並び（手前が先頭で、そのまま行動順）と、生成・行動の予定・倒した数。
    /// 「次の敵は誰か」を知っているのはここだけで、行動順も対象の振り直しも同じ答えを見る。
    /// </summary>
    public sealed class EnemyPartyModel
    {
        private readonly List<BattleEnemy> _enemies;
        private readonly List<UnitStatusModel> _statuses = new List<UnitStatusModel>();

        // 倒れた瞬間を数えるため、敵ごとに直前まで生きていたかを覚えておく
        private readonly Dictionary<BattleEnemy, bool> _wasAlive = new Dictionary<BattleEnemy, bool>();

        // 生きていた敵の HP が0になるたびに数えるので、生成で戻った敵は倒すたびに増え、生成を待つ枠は数えない
        public int DefeatedCount { get; private set; }

        public IReadOnlyList<BattleEnemy> Enemies => _enemies;

        // 生成を待つ枠・倒れた敵も含む、手前から順
        public IReadOnlyList<UnitStatusModel> Statuses => _statuses;

        public bool AreAllDefeated
        {
            get
            {
                foreach (var enemy in _enemies)
                {
                    if (!enemy.IsDefeated) return false;
                }

                return true;
            }
        }

        private readonly Subject<BattleEnemy> _summoned = new Subject<BattleEnemy>();
        public Observable<BattleEnemy> Summoned => _summoned;

        public EnemyPartyModel(IEnumerable<BattleEnemy> enemies)
        {
            _enemies = new List<BattleEnemy>(enemies);
            foreach (var enemy in _enemies)
            {
                _statuses.Add(enemy.Status);
                var captured = enemy;
                _wasAlive[enemy] = !enemy.IsDefeated;
                // 敵と同じだけ生きるので、購読は外さない
                enemy.Status.HpChanged.Subscribe(hp => HandleHpChanged(captured, hp.Current));
                enemy.Status.Revived.Subscribe(_ => _wasAlive[captured] = true);
                enemy.Status.TurnEnded.Subscribe(_ => HandleTurnEnded(captured));
            }
        }

        public IReadOnlyList<UnitStatusModel> GetLivingStatuses()
        {
            var living = new List<UnitStatusModel>();
            foreach (var enemy in _enemies)
            {
                if (!enemy.IsDefeated)
                {
                    living.Add(enemy.Status);
                }
            }

            return living;
        }

        // 手前から奥へ探し、末尾まで行ったら手前に戻る。ほかに生きている敵がいないか、敵でないユニットなら null
        public UnitStatusModel FindNextLivingTarget(UnitStatusModel target)
        {
            int index = IndexOf(target);
            if (index < 0) return null;

            for (int offset = 1; offset <= _enemies.Count; offset++)
            {
                var candidate = _enemies[(index + offset) % _enemies.Count];
                if (!candidate.IsDefeated) return candidate.Status;
            }

            return null;
        }

        // 最大HPに対する今のHPの割合が一番低いもの。同じなら手前の敵
        public UnitStatusModel FindWeakestLiving()
        {
            UnitStatusModel weakest = null;
            float weakestRatio = float.MaxValue;
            foreach (var enemy in _enemies)
            {
                if (enemy.IsDefeated) continue;

                float ratio = enemy.Status.MaxHp > 0 ? enemy.Status.CurrentHp / (float)enemy.Status.MaxHp : 0f;
                if (ratio < weakestRatio)
                {
                    weakest = enemy.Status;
                    weakestRatio = ratio;
                }
            }

            return weakest;
        }

        public int CountLivingAllies(BattleEnemy self)
        {
            int count = 0;
            foreach (var enemy in _enemies)
            {
                if (enemy != self && !enemy.IsDefeated)
                {
                    count++;
                }
            }
            return count;
        }

        // 倒れている生成用の枠を1つ戦場に戻し、初めからある状態効果も付け直す。戻せる枠が無ければ false
        public bool Summon(EnemyData data)
        {
            foreach (var enemy in _enemies)
            {
                if (!enemy.IsReserve || enemy.Data != data || !enemy.IsDefeated) continue;

                enemy.Status.Revive();
                foreach (var effect in data.CreateInitialStatusEffects())
                {
                    enemy.Status.StatusEffects.Add(effect);
                }
                enemy.SetPlan(null);
                _summoned.OnNext(enemy);
                return true;
            }
            return false;
        }

        public void PlanActions(int turnNumber, System.Random random)
        {
            foreach (var enemy in _enemies)
            {
                if (enemy.IsDefeated)
                {
                    enemy.SetPlan(null);
                    continue;
                }
                var context = new EnemyPickContext(
                    enemy.Status.CurrentHp,
                    enemy.Status.MaxHp,
                    CountLivingAllies(enemy),
                    turnNumber,
                    enemy.TurnsAlone,
                    random);
                enemy.SetPlan(enemy.Data.PickCards(context));
            }
        }

        // 敵でなければ空
        public IReadOnlyList<CardData> PlannedActionsOf(UnitStatusModel status)
        {
            int index = IndexOf(status);
            return index < 0 ? Array.Empty<CardData>() : _enemies[index].PlannedCards.CurrentValue;
        }

        // 敵でなければ 0
        public int AllowedActionCountOf(UnitStatusModel status)
        {
            int index = IndexOf(status);
            return index < 0 ? 0 : _enemies[index].AllowedActionCount;
        }

        // 敵でなければ null
        public EnemyData DataOf(UnitStatusModel status)
        {
            int index = IndexOf(status);
            return index < 0 ? null : _enemies[index].Data;
        }

        // 予定はその番のためのものなので、番を終えたら消す
        private void HandleTurnEnded(BattleEnemy enemy)
        {
            enemy.SetPlan(null);
            enemy.CountTurnEnd(CountLivingAllies(enemy) > 0);
        }

        private void HandleHpChanged(BattleEnemy enemy, int currentHp)
        {
            bool alive = currentHp > 0;
            if (_wasAlive[enemy] && !alive)
            {
                DefeatedCount++;
            }
            _wasAlive[enemy] = alive;
        }

        private int IndexOf(UnitStatusModel status)
        {
            for (int i = 0; i < _enemies.Count; i++)
            {
                if (_enemies[i].Status == status) return i;
            }

            return -1;
        }
    }
}
