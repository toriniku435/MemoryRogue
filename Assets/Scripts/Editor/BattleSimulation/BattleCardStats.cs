using System.Collections.Generic;
using System.Linq;
using R3;
using ToriStudio.MemoryRogue.Features.Battle;
using ToriStudio.MemoryRogue.Features.Cards;
using ToriStudio.MemoryRogue.Features.Statuses;
using ToriStudio.MemoryRogue.Features.Units;

namespace ToriStudio.MemoryRogue.Editor.BattleSimulation
{
    /// <summary>
    /// プレイヤーのカードごとの、使った回数と敵のHPを減らした量。戦闘を外から見て数えるだけで、進め方には触れない。
    /// ブロックに吸われた分と倒した後の余りは数えない。ウイルスなど後から効くダメージは、その効果を最後に付けたカードの分にする。
    /// </summary>
    public sealed class BattleCardStats
    {
        /// <summary>
        /// カード1種類の、全戦闘を通した合計。
        /// </summary>
        private sealed class Total
        {
            public int UseCount;
            public long Damage;
        }

        /// <summary>
        /// 見ている敵1体の、直前のHPと、効果ごとの付けたカード。
        /// </summary>
        private sealed class WatchedEnemy
        {
            public readonly Dictionary<string, CardData> Appliers = new Dictionary<string, CardData>();
            public int Hp;
        }

        private readonly Dictionary<CardData, Total> _totals = new Dictionary<CardData, Total>();

        // プレイヤーのカードが効いている間だけ入る
        private CardData _executing;

        public int BattleCount { get; private set; }
        public long TotalDamage => _totals.Values.Sum(total => total.Damage);

        // 戦闘が始まる前に呼ぶ
        public void Watch(BattleRules rules, BattleProgress progress)
        {
            BattleCount++;
            _executing = null;
            progress.OnCardExecuting += (user, card, _) => HandleCardExecuting(user == rules.Player ? card : null);
            progress.OnCardExecuted += () => _executing = null;
            foreach (var enemy in rules.Enemies.Statuses)
            {
                WatchEnemy(enemy);
            }
        }

        public int UseCountOf(CardData card) => _totals.TryGetValue(card, out var total) ? total.UseCount : 0;

        public long DamageOf(CardData card) => _totals.TryGetValue(card, out var total) ? total.Damage : 0;

        public float UsesPerBattle(CardData card) => BattleCount == 0 ? 0f : UseCountOf(card) / (float)BattleCount;

        public float DamagePerBattle(CardData card) => BattleCount == 0 ? 0f : DamageOf(card) / (float)BattleCount;

        public float DamagePerUse(CardData card) => UseCountOf(card) == 0 ? 0f : DamageOf(card) / (float)UseCountOf(card);

        private void HandleCardExecuting(CardData card)
        {
            _executing = card;
            if (card == null) return;
            TotalOf(card).UseCount++;
        }

        // モデルは戦闘と一緒に捨てられるので、購読は外さない
        private void WatchEnemy(UnitStatusModel enemy)
        {
            var watched = new WatchedEnemy { Hp = enemy.CurrentHp };
            enemy.StatusEffects.Applied.Subscribe(effect =>
            {
                if (_executing != null)
                {
                    watched.Appliers[effect.Id] = _executing;
                }
            });
            enemy.Revived.Subscribe(_ =>
            {
                watched.Hp = enemy.CurrentHp;
                watched.Appliers.Clear();
            });
            enemy.HpChanged.Subscribe(hp =>
            {
                int damage = watched.Hp - hp.Current;
                watched.Hp = hp.Current;
                if (damage <= 0) return;

                var card = FindCause(enemy, watched);
                if (card != null)
                {
                    TotalOf(card).Damage += damage;
                }
            });
        }

        // カードを使っていない間に敵が減ったのは、付けておいた効果のせい。敵が自分から払ったHPなら null
        private CardData FindCause(UnitStatusModel enemy, WatchedEnemy watched)
        {
            if (_executing != null) return _executing;

            string effectId = enemy.LastHpChangeType switch
            {
                HpChangeType.Heal => HealReversalStatusEffect.EffectId,
                HpChangeType.PayHp => GlitchStatusEffect.EffectId,
                _ => enemy.LastHpChangeSource?.Id,
            };
            return effectId != null && watched.Appliers.TryGetValue(effectId, out var card) ? card : null;
        }

        private Total TotalOf(CardData card)
        {
            if (!_totals.TryGetValue(card, out var total))
            {
                total = new Total();
                _totals[card] = total;
            }
            return total;
        }
    }
}
