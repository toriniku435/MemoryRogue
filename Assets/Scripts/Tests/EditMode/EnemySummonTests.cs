using System.Reflection;
using NUnit.Framework;
using R3;
using UnityEngine;
using ToriStudio.MemoryRogue.Features.Battle;
using ToriStudio.MemoryRogue.Features.Cards;
using ToriStudio.MemoryRogue.Features.Statuses;
using ToriStudio.MemoryRogue.Features.Units;

namespace ToriStudio.MemoryRogue.Tests.EditMode
{
    /// <summary>
    /// 敵の生成: 生成カードを持つ敵の分だけ倒れた枠が用意され、生成で戦場に戻り、倒されたらまた戻せる
    /// </summary>
    public sealed class EnemySummonTests
    {
        private EnemyData _minion;
        private CardData _summonCard;
        private EnemyData _boss;

        [SetUp]
        public void SetUp()
        {
            _minion = NewEnemy("Minion", 80);
            _summonCard = NewSummonCard(_minion, 40);
            _boss = NewEnemy("Boss", 300, _summonCard);
        }

        [Test]
        public void Reserve_IsCreatedDefeated_WithTheSummonHp()
        {
            var party = NewParty();

            Assert.AreEqual(2, party.Enemies.Count);
            var reserve = party.Enemies[1];
            Assert.IsTrue(reserve.IsReserve);
            Assert.IsTrue(reserve.IsDefeated);
            Assert.AreEqual(40, reserve.Status.MaxHp);
            Assert.AreEqual(0, party.CountLivingAllies(party.Enemies[0]), "倒れた枠は味方に数えない");
            Assert.IsFalse(party.AreAllDefeated);
        }

        [Test]
        public void Summon_BringsTheReserveBack_AndCanRepeatAfterItIsDefeated()
        {
            var party = NewParty();
            var reserve = party.Enemies[1];
            BattleEnemy summoned = null;
            party.Summoned.Subscribe(e => summoned = e);

            Assert.IsTrue(party.Summon(_minion));
            Assert.AreSame(reserve, summoned);
            Assert.AreEqual(40, reserve.Status.CurrentHp);
            Assert.IsFalse(party.Summon(_minion), "出ている間は出せない");

            reserve.Status.ChangeHp(HpChangeType.TakePiercingDamage, -40);
            Assert.IsTrue(party.Summon(_minion));
            Assert.AreEqual(40, reserve.Status.CurrentHp);
        }

        // 生成は回復ではない: 回復反転があってもダメージにならず、状態効果も消える
        [Test]
        public void Revive_IgnoresHealInterventions_AndClearsStatusEffects()
        {
            var unit = new UnitStatusModel(40, 0);
            unit.ChangeHp(HpChangeType.TakePiercingDamage, -40);
            unit.StatusEffects.Add(new HealReversalStatusEffect(turns: 2));
            bool revived = false;
            bool hpChanged = false;
            unit.Revived.Subscribe(_ => revived = true);
            unit.HpChanged.Subscribe(_ => hpChanged = true);

            unit.Revive();

            Assert.AreEqual(40, unit.CurrentHp);
            Assert.IsEmpty(unit.StatusEffects);
            Assert.IsTrue(revived);
            Assert.IsFalse(hpChanged, "回復の数字やログを出さない");
        }

        // 敵が生成カードを使うと、敵の並びに生成を頼む
        [Test]
        public void ExecuteEnemyCard_WithASummonEffect_AsksToSummon()
        {
            var party = NewParty();
            var player = new UnitStatusModel(100, 10);
            var effects = new CardEffectApplyUseCase(
                player,
                new BattleTargetResolver(player, null, null, null),
                party,
                new System.Random(0));

            effects.ExecuteEnemyCard(_summonCard, party.Enemies[0].Status, player);

            Assert.IsFalse(party.Enemies[1].IsDefeated);
            Assert.AreEqual(100, player.CurrentHp, "生成はプレイヤーに何もしない");
        }

        [Test]
        public void TurnsAlone_CountsOnlyWhileNoAllyIsAlive()
        {
            var enemy = new BattleEnemy(_boss, new UnitStatusModel(300, 0));

            enemy.CountTurnEnd(hasLivingAlly: false);
            enemy.CountTurnEnd(hasLivingAlly: false);
            Assert.AreEqual(2, enemy.TurnsAlone);

            enemy.CountTurnEnd(hasLivingAlly: true);
            Assert.AreEqual(0, enemy.TurnsAlone);
        }

        // 敵の並びは、ターン終わりの効果の解決に合わせて自分で予定を消し、独りのターンを数える
        [Test]
        public void ResolveTurnEndEffects_ClearsThePlan_AndCountsTurnsAlone()
        {
            var party = NewParty();
            var boss = party.Enemies[0];
            boss.SetPlan(new[] { _summonCard });

            boss.Status.ResolveTurnEndEffects();
            Assert.IsEmpty(boss.PlannedCards.CurrentValue);
            Assert.AreEqual(1, boss.TurnsAlone);

            party.Summon(_minion);
            boss.Status.ResolveTurnEndEffects();
            Assert.AreEqual(0, boss.TurnsAlone, "味方が生きていれば数え直す");
        }

        private void SetPrivateField(object target, string fieldName, object value)
        {
            FieldInfo field = null;
            for (var t = target.GetType(); t != null && field == null; t = t.BaseType)
            {
                field = t.GetField(fieldName, BindingFlags.Instance | BindingFlags.NonPublic);
            }
            field.SetValue(target, value);
        }

        private EnemyData NewEnemy(string id, int maxHp, params CardData[] cards)
        {
            var enemy = ScriptableObject.CreateInstance<EnemyData>();
            SetPrivateField(enemy, "_id", id);
            SetPrivateField(enemy, "_maxHp", maxHp);
            SetPrivateField(enemy, "_cards", cards);
            return enemy;
        }

        private CardData NewCard(string id, params CardEffectBase[] effects)
        {
            var card = ScriptableObject.CreateInstance<CardData>();
            SetPrivateField(card, "_id", id);
            SetPrivateField(card, "_effects", effects);
            return card;
        }

        private CardData NewSummonCard(EnemyData summoned, int hp)
        {
            var effect = new SummonEnemyCardEffect(enemy: summoned, hp: hp);
            return NewCard("Summon", effect);
        }

        private EnemyPartyModel NewParty()
        {
            var enemies = BattleEnemyFactory.Create(new[] { _boss }, 1, EnemyStrength.None);
            enemies.AddRange(BattleEnemyFactory.CreateReserves(enemies, EnemyStrength.None));
            return new EnemyPartyModel(enemies);
        }
    }
}
