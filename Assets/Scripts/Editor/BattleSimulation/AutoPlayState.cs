using System;
using System.Collections.Generic;
using System.Linq;
using ToriStudio.MemoryRogue.Features.Battle;
using ToriStudio.MemoryRogue.Features.Cards;
using ToriStudio.MemoryRogue.Features.Statuses;
using ToriStudio.MemoryRogue.Features.Units;

namespace ToriStudio.MemoryRogue.Editor.BattleSimulation
{
    /// <summary>
    /// 自動の遊び手が頭の中で進める戦況。戦闘のモデルから写し取り、カードを順に当ててみて（Apply）、敵の番を越えた後の良さを点にする（Evaluate）。
    /// 本物のモデルは動かさない。見積もりなので本編の効果を大まかに写しただけで、実際の結果は BattleProgress が決める。
    /// </summary>
    internal sealed class AutoPlayState
    {
        /// <summary>
        /// 敵1体の見込み。
        /// </summary>
        private struct Enemy
        {
            public int Hp;
            public int MaxHp;
            public int Block;
            public int Poison;
            public int Worm;
            // 予告されている攻撃の合計と、強化などを剥がしたときの合計
            public int Attack;
            public int BaseAttack;
            // 予告されている、味方への回復
            public int PlannedHeal;
            public bool IsReversed;
            public bool IsStunned;
            public bool BlocksVirus;
            public bool BlocksReversal;
            public bool BlocksKill;
        }

        /// <summary>
        /// プレイヤーと、カードの使い方にまつわる見込み。
        /// </summary>
        private struct PlayerSide
        {
            public int Hp;
            public int Block;
            public int Overcharge;
            public int Poison;
            public int Regeneration;
            public int Strength;
            // 写し取った後に増減した強化
            public int AddedStrength;
            public bool IsFormatted;
            public bool IsReversed;
            public int Tokens;
            public int Repeat;
            public bool ReturnsNext;
            public int ChainStep;
            public int DefeatCount;
            public int PurgedCount;
            public float FutureValue;
            public CardProfile Previous;
            public int PreviousPurgeCount;
        }

        // 戦闘が終わるまで効き続ける効果を、あと何ターン分と見るか
        private const int LastingTurns = 4;
        // 1ターンに攻撃を2回ほど使うと見る
        private const int StrengthValue = LastingTurns * 2;
        private const float WinBonus = 1000f;
        private const float KillBonus = 15f;
        private const float DamageValue = 1.3f;
        // HPの平方根に掛けるので、弱っている敵を削るほど得になる。散らさず1体ずつ倒し切らせるため
        private const float FocusValue = 3f;
        private const float DeathPenalty = 500f;
        // 余ったブロックは次のターンに残る
        private const float SpareBlockRate = 0.7f;
        private const float OverchargeRate = 0.5f;
        private const float LastingPlayerRate = 0.6f;
        // パージしたカードは、この戦闘でもう使えない
        private const float PurgeCost = 3f;
        private const float TokenValue = 0.02f;
        private const float ReversalTurnValue = 1f;
        // 敵を回復するカードを持っていれば、回復反転はその準備になる
        private const float ReversalSetupValue = 12f;

        private readonly BattleRules _rules;
        private readonly int _maxHp;
        private readonly bool _hasEnemyHealCard;
        private readonly Enemy[] _initialEnemies;
        private readonly PlayerSide _initialPlayer;
        private readonly Enemy[] _enemies;
        private PlayerSide _player;
        private int _focus;

        public IReadOnlyList<UnitStatusModel> LivingEnemies { get; }

        // ループバックで次の手札に戻るカード。無ければ null
        public CardProfile Returned { get; private set; }

        public AutoPlayState(BattleRules rules, Func<CardData, CardProfile> profileOf)
        {
            _rules = rules;
            var player = rules.Player;
            _maxHp = Math.Max(1, player.MaxHp);
            _hasEnemyHealCard = rules.Piles.Deck.Cards.Concat(rules.Piles.HandCards).Concat(rules.Piles.Discard.Cards)
                .Any(card => profileOf(card).Effects.Any(effect => effect.EnemyHeal > 0));
            var living = rules.Enemies.Enemies.Where(enemy => !enemy.IsDefeated).ToList();
            LivingEnemies = living.Select(enemy => enemy.Status).ToList();
            _initialEnemies = living.Select(enemy => Capture(enemy, profileOf)).ToArray();
            _enemies = new Enemy[_initialEnemies.Length];
            _initialPlayer = new PlayerSide
            {
                Hp = player.CurrentHp,
                Block = player.StatusEffects.BlockValue,
                Overcharge = player.StatusEffects.OverchargeValue,
                Poison = ValueOf(player, PoisonStatusEffect.EffectId) + ValueOf(player, WormStatusEffect.EffectId),
                Regeneration = ValueOf(player, RegenerationStatusEffect.EffectId),
                Strength = ValueOf(player, StrengthStatusEffect.EffectId),
                IsReversed = Has(player, HealReversalStatusEffect.EffectId),
                Tokens = rules.Tokens.Tokens,
                // 前のターンに使ったマルチスレッド・ループバックが残っていることがある
                Repeat = Math.Max(1, player.StatusEffects.CalculateLimit(StatLimitType.CardRepeat, 1)),
                ReturnsNext = player.StatusEffects.CalculateCardDestination(CardDestination.Discard) == CardDestination.ReturnToHand,
                ChainStep = ValueOf(player, ExploitChainStatusEffect.EffectId),
                DefeatCount = rules.Enemies.DefeatedCount,
            };
        }

        // 写し取ったときの戦況に戻す。トークンは積むときに払うので、先に引いておく
        public void Reset(int focus, int queuedTokenCost)
        {
            Array.Copy(_initialEnemies, _enemies, _enemies.Length);
            _player = _initialPlayer;
            _player.Tokens -= queuedTokenCost;
            _focus = focus;
            Returned = null;
        }

        // handCount は実行するときに手札に残っている枚数
        public void Apply(CardProfile card, int purgeCount, int handCount)
        {
            int repeat = _player.Repeat;
            bool returnsNext = _player.ReturnsNext;
            _player.Repeat = 1;
            _player.ReturnsNext = false;
            _player.PurgedCount += purgeCount;

            var applied = card.RepeatsPrevious ? _player.Previous : card;
            int appliedPurgeCount = card.RepeatsPrevious ? _player.PreviousPurgeCount : purgeCount;
            for (int i = 0; i < repeat && applied != null; i++)
            {
                if (card.RepeatsPrevious)
                {
                    if (_player.Tokens < applied.TokenCost) break;
                    _player.Tokens -= applied.TokenCost;
                }
                ApplyOnce(applied, appliedPurgeCount, handCount, skipChainSteps: card.RepeatsPrevious);
            }

            if (repeat > 1 || card.PurgeOnUse)
            {
                _player.PurgedCount++;
            }
            else if (returnsNext)
            {
                Returned = card;
            }
            if (card.RepeatsPrevious) return;
            _player.Previous = card;
            _player.PreviousPurgeCount = purgeCount;
        }

        // 敵の番を1回越えた後の良さ。ダメージ1・HP1が約1点
        public float Evaluate()
        {
            float score = _player.FutureValue - _player.PurgedCount * PurgeCost + _player.Tokens * TokenValue;
            int incoming = 0;
            bool anyAlive = false;
            foreach (var enemy in _enemies)
            {
                if (enemy.Hp <= 0)
                {
                    score += KillBonus;
                    continue;
                }
                incoming += enemy.IsStunned ? 0 : enemy.Attack;
                int lasting = Math.Min(enemy.Hp, (enemy.Poison + enemy.Worm) * LastingTurns);
                anyAlive = true;
                score += (lasting - enemy.Hp - enemy.Block * 0.5f) * DamageValue;
                score -= (float)Math.Sqrt(enemy.Hp - lasting) * FocusValue;
                if (enemy.IsReversed)
                {
                    score += enemy.PlannedHeal * 2;
                }
            }
            if (!anyAlive) return score + WinBonus + _player.Hp;

            int unblocked = Math.Max(0, incoming - _player.Block);
            int hp = _player.Hp - Math.Max(0, unblocked - _player.Overcharge);
            if (hp <= 0) return score - DeathPenalty + hp;

            score += HpScore(hp);
            score += Math.Max(0, _player.Overcharge - unblocked) * OverchargeRate;
            score += Math.Max(0, _player.Block - incoming) * SpareBlockRate;
            int regeneration = _player.IsReversed ? -_player.Regeneration : _player.Regeneration;
            score += (regeneration - _player.Poison) * LastingTurns * LastingPlayerRate;
            score += _player.Strength * StrengthValue;
            return score;
        }

        // 減るほど1点が重くなる（満タン近くは攻め、減ったら守る）
        private float HpScore(int hp)
        {
            return 1.5f * hp - 0.35f * hp * hp / _maxHp;
        }

        private void ApplyOnce(CardProfile card, int purgeCount, int handCount, bool skipChainSteps)
        {
            int target = FindTarget();
            if (target < 0) return;
            foreach (var effect in card.Effects)
            {
                if (skipChainSteps && effect.ChainStep > 0) continue;
                ApplyAttack(effect, target, purgeCount, handCount);
                ApplyToEnemy(effect, target);
                ApplyToPlayer(effect, purgeCount);
            }
        }

        // 狙った敵が倒れていたら、次の生きている敵へ（BattleTargetResolver.Resolve と同じ）。いなければ -1
        private int FindTarget()
        {
            for (int i = 0; i < _enemies.Length; i++)
            {
                int index = (_focus + i) % _enemies.Length;
                if (_enemies[index].Hp > 0) return index;
            }
            return -1;
        }

        private void ApplyAttack(EffectProfile effect, int target, int purgeCount, int handCount)
        {
            int damage = effect.Damage
                + effect.DamagePerPurge * purgeCount
                + effect.DamagePerHandCard * handCount
                + effect.FlushDamage + (handCount == 0 ? effect.FlushBonus : 0)
                + effect.FinishDamage + (_enemies[target].Hp <= _enemies[target].MaxHp / 2 ? effect.FinishBonus : 0)
                + effect.DefeatDamage + effect.DamagePerDefeat * _player.DefeatCount
                + _player.Hp * effect.DamagePercent / 100
                + (effect.IsBlockStrike ? _player.Block : 0);
            if (effect.IsBlockStrike)
            {
                _player.Block /= 2;
            }
            if (damage <= 0) return;

            damage = _player.IsFormatted
                ? damage
                : _rules.Player.StatusEffects.CalculateDealtValue(DealtValueType.AttackDamage, damage);
            damage += _player.AddedStrength;
            if (!effect.HitsAll)
            {
                Hit(target, damage, effect.IsPiercing);
                return;
            }
            for (int i = 0; i < _enemies.Length; i++)
            {
                Hit(i, damage, effect.IsPiercing);
            }
        }

        private void Hit(int index, int damage, bool isPiercing)
        {
            if (_enemies[index].Hp <= 0) return;
            int absorbed = isPiercing ? 0 : Math.Min(damage, _enemies[index].Block);
            _enemies[index].Block -= absorbed;
            Hurt(index, damage - absorbed);
        }

        private void Hurt(int index, int damage)
        {
            if (_enemies[index].Hp <= 0 || damage <= 0) return;
            _enemies[index].Hp = Math.Max(0, _enemies[index].Hp - damage);
            if (_enemies[index].Hp == 0)
            {
                _player.DefeatCount++;
            }
        }

        private void ApplyToEnemy(EffectProfile effect, int target)
        {
            if (effect.IsBlockBreak)
            {
                _enemies[target].Block = 0;
            }
            if (effect.StunTurns > 0)
            {
                _enemies[target].IsStunned = true;
            }
            if (!_enemies[target].BlocksVirus)
            {
                _enemies[target].Poison = Stack(_enemies[target].Poison, effect.Poison);
                _enemies[target].Worm = Stack(_enemies[target].Worm, effect.Worm);
            }
            if (effect.EnemyHeal > 0)
            {
                // 満タンなら増えないが、敵に得をさせる手なので同じだけ損と見る
                if (_enemies[target].IsReversed) Hurt(target, effect.EnemyHeal);
                else if (_enemies[target].Hp > 0) _enemies[target].Hp += effect.EnemyHeal;
            }
            if (effect.ReversalTurns > 0)
            {
                Reverse(target, effect.ReversalTurns);
            }
            ApplyChain(effect, target);

            for (int i = 0; i < _enemies.Length; i++)
            {
                if (effect.PanicTurns > 0)
                {
                    Reverse(i, effect.PanicTurns);
                }
                if (effect.AllPoison > 0 && !_enemies[i].BlocksVirus)
                {
                    _enemies[i].Poison = Stack(_enemies[i].Poison, effect.AllPoison);
                }
                if (effect.IsFormat)
                {
                    _enemies[i].Block = 0;
                    _enemies[i].Poison = 0;
                    _enemies[i].Worm = 0;
                    _enemies[i].IsStunned = false;
                    _enemies[i].IsReversed = false;
                    _enemies[i].Attack = _enemies[i].BaseAttack;
                }
            }
        }

        private void Reverse(int index, int turns)
        {
            if (_enemies[index].Hp <= 0 || _enemies[index].IsReversed || _enemies[index].BlocksReversal) return;
            _enemies[index].IsReversed = true;
            _player.FutureValue += turns * ReversalTurnValue + (_hasEnemyHealCard ? ReversalSetupValue : 0f);
        }

        private void ApplyChain(EffectProfile effect, int target)
        {
            if (effect.ChainStep <= 0) return;
            bool continues = effect.ChainStep == 1 || _player.ChainStep == effect.ChainStep - 1;
            _player.ChainStep = continues ? effect.ChainStep : 0;
            if (!continues || effect.ChainStep < 3) return;
            _player.ChainStep = 0;
            if (!_enemies[target].BlocksKill)
            {
                Hurt(target, _enemies[target].Hp);
            }
        }

        private void ApplyToPlayer(EffectProfile effect, int purgeCount)
        {
            _player.Hp -= Math.Min(effect.HpCost, _player.Hp - 1);
            _player.Block += effect.Block + effect.BlockPerPurge * purgeCount + _player.Hp * effect.BlockPercent / 100;
            HealPlayer(effect.Heal + effect.HealPerPurge * purgeCount);
            _player.Regeneration = Math.Max(_player.Regeneration, effect.Regeneration);
            _player.Poison = Stack(_player.Poison, effect.AllPoison);
            int strength = Stack(_player.Strength, effect.Strength);
            _player.AddedStrength += strength - _player.Strength;
            _player.Strength = strength;
            _player.FutureValue += effect.FutureValue;
            _player.IsReversed |= effect.PanicTurns > 0;
            _player.Repeat = Math.Max(_player.Repeat, effect.Repeat);
            _player.ReturnsNext |= effect.IsLoopback;
            if (!effect.IsFormat) return;

            _player.Block = 0;
            _player.Overcharge = 0;
            _player.Poison = 0;
            _player.Regeneration = 0;
            _player.Strength = 0;
            _player.AddedStrength = 0;
            _player.IsFormatted = true;
            _player.IsReversed = false;
        }

        private void HealPlayer(int heal)
        {
            if (heal <= 0) return;
            if (_player.IsReversed)
            {
                int absorbed = Math.Min(heal, _player.Overcharge);
                _player.Overcharge -= absorbed;
                _player.Hp -= heal - absorbed;
                return;
            }
            int healed = Math.Min(heal, _maxHp - _player.Hp);
            _player.Hp += healed;
            int limit = _maxHp * OverchargeStatusEffect.CapPercent / 100;
            _player.Overcharge = Math.Max(_player.Overcharge, Math.Min(limit, _player.Overcharge + heal - healed));
        }

        // 強化と継続ダメージの重ね掛けは、大きい方 +1
        private int Stack(int current, int value)
        {
            if (value <= 0) return current;
            return current <= 0 ? value : Math.Max(current, value) + 1;
        }

        private Enemy Capture(BattleEnemy enemy, Func<CardData, CardProfile> profileOf)
        {
            var status = enemy.Status;
            var captured = new Enemy
            {
                Hp = status.CurrentHp,
                MaxHp = status.MaxHp,
                Block = status.StatusEffects.BlockValue,
                Poison = ValueOf(status, PoisonStatusEffect.EffectId),
                Worm = ValueOf(status, WormStatusEffect.EffectId),
                IsReversed = Has(status, HealReversalStatusEffect.EffectId),
                BlocksVirus = Has(status, VirusImmunityStatusEffect.EffectId),
                BlocksReversal = Has(status, CorruptionImmunityStatusEffect.EffectId),
                BlocksKill = Has(status, KillImmunityStatusEffect.EffectId),
            };

            var planned = enemy.PlannedCards.CurrentValue;
            for (int i = 0; i < enemy.AllowedActionCount; i++)
            {
                foreach (var effect in planned[i].Effects)
                {
                    if (effect == null) continue;
                    var values = new Dictionary<string, object>();
                    effect.AddDescriptionValues(values);
                    int percent = values.TryGetValue("targetHpPercent", out object ratio) ? Convert.ToInt32(ratio) : 0;
                    int damage = _rules.Player.CurrentHp * percent / 100
                        + (values.TryGetValue("damage", out object fixedDamage) ? Convert.ToInt32(fixedDamage) : 0);
                    if (damage > 0)
                    {
                        captured.BaseAttack += damage;
                        captured.Attack += status.StatusEffects.CalculateDealtValue(DealtValueType.AttackDamage, damage);
                    }
                    captured.PlannedHeal += values.TryGetValue("allyHeal", out object heal) ? Convert.ToInt32(heal) : 0;
                }
            }
            return captured;
        }

        private int ValueOf(UnitStatusModel unit, string id)
        {
            foreach (var effect in unit.StatusEffects)
            {
                if (effect.Id == id) return effect.Value;
            }
            return 0;
        }

        private bool Has(UnitStatusModel unit, string id)
        {
            foreach (var effect in unit.StatusEffects)
            {
                if (effect.Id == id) return true;
            }
            return false;
        }
    }
}
