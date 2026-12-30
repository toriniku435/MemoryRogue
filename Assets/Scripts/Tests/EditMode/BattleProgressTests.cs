using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;
using ToriStudio.MemoryRogue.Features.Battle;
using ToriStudio.MemoryRogue.Features.Cards;
using ToriStudio.MemoryRogue.Features.Statuses;
using ToriStudio.MemoryRogue.Features.Units;

namespace ToriStudio.MemoryRogue.Tests.EditMode
{
    /// <summary>
    /// 戦闘の進め方の決まり: 画面なしで決着まで回せること、知らせが効果より先に飛ぶこと、敵の番の段の並び、カード切れ、同じシードなら同じ戦闘になること。
    /// </summary>
    public sealed class BattleProgressTests
    {
        private readonly List<Object> _assets = new List<Object>();

        private CardData _attack;
        private CardData _purgedAttack;

        [SetUp]
        public void SetUp()
        {
            _attack = NewCard("Attack", new BasicAttackCardEffect(damage: 10));
            _purgedAttack = NewCard("PurgedAttack", new BasicAttackCardEffect(damage: 1));
            SetPrivateField(_purgedAttack, "_purgeOnUse", true);
        }

        [TearDown]
        public void TearDown()
        {
            foreach (var asset in _assets)
            {
                Object.DestroyImmediate(asset);
            }
            _assets.Clear();
        }

        [Test]
        public void Battle_RunsToTheEnd_WithoutAScreen()
        {
            var rules = NewRules(playerHp: 100, Deck(_attack, 10), NewEnemy(50));
            var progress = new BattleProgress(rules);

            for (int turn = 0; turn < 20 && !progress.IsOver; turn++)
            {
                progress.StartPlayerTurn();
                QueueAll(rules);
                while (progress.HasNextCard)
                {
                    progress.ExecuteNextCard();
                }
                progress.EndPlayerTurn();
                if (progress.IsOver) break;
                progress.EnemyTurn().Count();
            }

            Assert.IsTrue(progress.IsOver);
            Assert.IsFalse(progress.IsPlayerDefeated);
            Assert.IsTrue(progress.IsVictory);
            Assert.AreEqual(2, progress.TurnNumber, "1ターンに3枚、10ダメージずつ");
        }

        // ログは「使った」の行が結果の数字より先に並ぶ
        [Test]
        public void ExecuteNextCard_TellsBeforeTheDamage()
        {
            var rules = NewRules(playerHp: 100, Deck(_attack, 10), NewEnemy(50));
            var progress = new BattleProgress(rules);
            var enemy = rules.Enemies.Statuses[0];
            int hpWhenExecuting = -1;
            int hpWhenExecuted = -1;
            progress.OnCardExecuting += (user, card, target) => hpWhenExecuting = target.CurrentHp;
            progress.OnCardExecuted += () => hpWhenExecuted = enemy.CurrentHp;

            progress.StartPlayerTurn();
            rules.QueueUseCase.Queue(_attack, 0, enemy);
            progress.ExecuteNextCard();

            Assert.AreEqual(50, hpWhenExecuting);
            Assert.AreEqual(40, hpWhenExecuted);
        }

        [Test]
        public void ExecuteNextCard_WhenNothingIsQueued_DoesNothing()
        {
            var rules = NewRules(playerHp: 100, Deck(_attack, 10), NewEnemy(50));
            var progress = new BattleProgress(rules);
            bool told = false;
            progress.OnCardExecuted += () => told = true;

            progress.ExecuteNextCard();

            Assert.IsFalse(told);
        }

        // 段は、それが起きる直前に返る（回す側がその前に間を置ける）
        [Test]
        public void EnemyTurn_ReturnsEachStepJustBeforeItHappens()
        {
            var rules = NewRules(playerHp: 100, Deck(_attack, 10), NewEnemy(50, _attack), NewEnemy(50, _attack));
            var progress = new BattleProgress(rules);
            foreach (var enemy in rules.Enemies.Enemies)
            {
                enemy.SetPlan(new[] { _attack });
            }
            rules.Enemies.Statuses[1].StatusEffects.Add(new StrengthStatusEffect(1));

            var steps = new List<EnemyTurnStep>();
            var playerHp = new List<int>();
            foreach (var step in progress.EnemyTurn())
            {
                steps.Add(step);
                playerHp.Add(rules.Player.CurrentHp);
            }

            Assert.AreEqual(
                new[]
                {
                    EnemyTurnStep.Action,
                    EnemyTurnStep.NextEnemy,
                    EnemyTurnStep.Action,
                    EnemyTurnStep.TurnEndEffects,
                },
                steps);
            Assert.AreEqual(new[] { 100, 90, 90, 79 }, playerHp);
        }

        [Test]
        public void EnemyTurn_StopsWhenThePlayerFalls()
        {
            var rules = NewRules(playerHp: 10, Deck(_attack, 10), NewEnemy(50), NewEnemy(50));
            var progress = new BattleProgress(rules);
            foreach (var enemy in rules.Enemies.Enemies)
            {
                enemy.SetPlan(new[] { _attack });
            }

            Assert.AreEqual(new[] { EnemyTurnStep.Action }, progress.EnemyTurn().ToArray());
            Assert.IsTrue(progress.IsOver);
            Assert.IsFalse(progress.IsVictory);
        }

        [Test]
        public void DeckExhausted_IsToldOnce_AndEndsTheBattle()
        {
            var rules = NewRules(playerHp: 100, Deck(_purgedAttack, 1), NewEnemy(50));
            var progress = new BattleProgress(rules);
            int told = 0;
            progress.OnDeckExhausted += () => told++;

            progress.StartPlayerTurn();
            QueueAll(rules);
            progress.ExecuteNextCard();

            Assert.AreEqual(1, told);
            Assert.IsTrue(progress.IsOver);
            Assert.IsFalse(progress.IsVictory, "敵が残っているのにカードが尽きたら負け");
            Assert.IsFalse(progress.HasNextCard);
        }

        // 最後の1枚で全滅させたら勝ち
        [Test]
        public void LastCardThatWins_IsNotDeckExhausted()
        {
            var rules = NewRules(playerHp: 100, Deck(_purgedAttack, 1), NewEnemy(1));
            var progress = new BattleProgress(rules);

            progress.StartPlayerTurn();
            QueueAll(rules);
            progress.ExecuteNextCard();

            Assert.IsTrue(progress.IsOver);
            Assert.IsFalse(progress.IsDeckExhausted);
            Assert.IsTrue(progress.IsVictory);
        }

        // シミュレータは、気になった1戦をシードから繰り返せることに頼る
        [Test]
        public void SameSeed_PlaysTheSameBattle()
        {
            string first = PlayAndRecord(seed: 7);

            Assert.AreEqual(first, PlayAndRecord(seed: 7));
            Assert.IsTrue(
                Enumerable.Range(100, 10).Any(seed => PlayAndRecord(seed) != first),
                "シードが違えば、違う戦闘にもなる");
        }

        // 山札の並び・敵の行動・確率の攻撃のすべてが運で変わる戦闘を、出たカードと HP の列にする
        private string PlayAndRecord(int seed)
        {
            var chance = NewCard("Chance", new ChanceAttackCardEffect(chancePercent: 50, damage: 5));
            var weak = NewCard("Weak", new BasicAttackCardEffect(damage: 1));
            var enemy = NewEnemy(500, _attack, weak, chance);
            SetPrivateField(enemy, "_minActionCount", 1);
            SetPrivateField(enemy, "_maxActionCount", 3);
            SetPrivateField(enemy, "_cardPicker", new RandomEnemyCardPicker());

            var deck = Deck(_attack, 4).Concat(Deck(weak, 4)).Concat(Deck(chance, 4)).ToArray();
            var rules = NewRules(seed, 200, deck, true, enemy);
            var progress = new BattleProgress(rules);
            var record = new List<string>();
            progress.OnCardExecuting += (user, card, target) => record.Add(card.Id + ":" + target.CurrentHp);
            for (int turn = 0; turn < 8 && !progress.IsOver; turn++)
            {
                progress.StartPlayerTurn();
                QueueAll(rules);
                while (progress.HasNextCard)
                {
                    progress.ExecuteNextCard();
                }
                progress.EndPlayerTurn();
                progress.EnemyTurn().Count();
            }
            return string.Join(",", record);
        }

        private void QueueAll(BattleRules rules)
        {
            while (rules.Piles.HandCount > 0 && rules.QueueUseCase.CanSelectCard(rules.Piles.HandCards[0]))
            {
                var card = rules.Piles.HandCards[0];
                rules.QueueUseCase.Queue(card, 0, rules.Targets.ChooseTarget(card, usePriority: true));
            }
        }

        private BattleRules NewRules(int playerHp, CardData[] deck, params EnemyData[] enemies)
        {
            return NewRules(0, playerHp, deck, false, enemies);
        }

        private BattleRules NewRules(int seed, int playerHp, CardData[] deck, bool shuffleDeck, params EnemyData[] enemies)
        {
            return new BattleRules(new BattleSetup(
                new UnitStatusModel(playerHp, 10),
                deck,
                shuffleDeck,
                tokens: 0,
                enemies,
                EnemyStrength.None,
                enemySlotCount: 2,
                new System.Random(seed)));
        }

        private CardData[] Deck(CardData card, int count) => Enumerable.Repeat(card, count).ToArray();

        private EnemyData NewEnemy(int maxHp, params CardData[] cards)
        {
            var enemy = ScriptableObject.CreateInstance<EnemyData>();
            _assets.Add(enemy);
            SetPrivateField(enemy, "_id", "Enemy");
            SetPrivateField(enemy, "_maxHp", maxHp);
            SetPrivateField(enemy, "_cards", cards);
            return enemy;
        }

        private CardData NewCard(string id, params CardEffectBase[] effects)
        {
            var card = ScriptableObject.CreateInstance<CardData>();
            _assets.Add(card);
            SetPrivateField(card, "_id", id);
            SetPrivateField(card, "_effects", effects);
            return card;
        }

        private void SetPrivateField(object target, string fieldName, object value)
        {
            target.GetType().GetField(fieldName, BindingFlags.Instance | BindingFlags.NonPublic).SetValue(target, value);
        }
    }
}
