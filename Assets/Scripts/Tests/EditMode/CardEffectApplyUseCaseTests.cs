using System;
using System.Collections.Generic;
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
    /// CardEffectApplyUseCase のテスト。プレイヤーのカードは倒れた対象を狙い直して当て、敵のカードはカードもコストも消費しない
    /// </summary>
    public sealed class CardEffectApplyUseCaseTests
    {
        [Test]
        public void ApplyPlayerCard_HitsTheTarget_AndReturnsIt()
        {
            var card = NewCard(cost: 1, new BasicAttackCardEffect(damage: 6));
            var player = new UnitStatusModel(maxHp: 30, maxStamina: 3);
            var enemy = new UnitStatusModel(maxHp: 30, maxStamina: 0);

            var hit = NewUseCase(player).ApplyPlayerCard(card, enemy, 0, 0, skipChainSteps: false);

            Assert.AreSame(enemy, hit);
            Assert.AreEqual(24, enemy.CurrentHp);
        }

        [Test]
        public void ApplyPlayerCard_ReaimsADefeatedTarget()
        {
            var card = NewCard(cost: 1, new BasicAttackCardEffect(damage: 6));
            var player = new UnitStatusModel(maxHp: 30, maxStamina: 3);
            var defeated = new UnitStatusModel(maxHp: 30, maxStamina: 0);
            var next = new UnitStatusModel(maxHp: 30, maxStamina: 0);
            defeated.ChangeHp(HpChangeType.TakePiercingDamage, -30);
            var useCase = NewUseCase(player, _ => next);

            var hit = useCase.ApplyPlayerCard(card, defeated, 0, 0, skipChainSteps: false);

            Assert.AreSame(next, hit);
            Assert.AreEqual(24, next.CurrentHp);
        }

        [Test]
        public void ExecuteEnemyCard_AppliesEffectToTarget()
        {
            var card = NewCard(cost: 1, new BasicAttackCardEffect(damage: 6));
            var enemy = new UnitStatusModel(maxHp: 30, maxStamina: 0);
            var player = new UnitStatusModel(maxHp: 30, maxStamina: 3);

            NewUseCase(player).ExecuteEnemyCard(card, enemy, player);

            Assert.AreEqual(24, player.CurrentHp);
        }

        // 敵はスタミナを持たない。行動量は EnemyData の行動回数と IEnemyCardPicker が決めるので、ここではコストを見ない
        [Test]
        public void ExecuteEnemyCard_IgnoresTheCost()
        {
            var card = NewCard(cost: 2, new BasicAttackCardEffect(damage: 6));
            var enemy = new UnitStatusModel(maxHp: 30, maxStamina: 0);
            var player = new UnitStatusModel(maxHp: 30, maxStamina: 3);

            NewUseCase(player).ExecuteEnemyCard(card, enemy, player);

            Assert.AreEqual(24, player.CurrentHp);
            Assert.AreEqual(0, enemy.Stamina.CurrentValue);
        }

        // ログが行動の行を結果の数字より先に並べられるよう、効果より先に知らせる
        [Test]
        public void ExecuteEnemyCard_NotifiesBeforeTheEffectApplies()
        {
            var card = NewCard(cost: 1, new BasicAttackCardEffect(damage: 6));
            var enemy = new UnitStatusModel(maxHp: 30, maxStamina: 0);
            var player = new UnitStatusModel(maxHp: 30, maxStamina: 3);
            var useCase = NewUseCase(player);
            var hpAtNotice = new List<int>();
            useCase.OnEnemyCardExecuting += (user, executed, target) =>
            {
                Assert.AreSame(enemy, user);
                Assert.AreSame(card, executed);
                Assert.AreSame(player, target);
                hpAtNotice.Add(target.CurrentHp);
            };

            useCase.ExecuteEnemyCard(card, enemy, player);

            CollectionAssert.AreEqual(new[] { 30 }, hpAtNotice);
        }

        private CardEffectApplyUseCase NewUseCase(
            UnitStatusModel player,
            Func<UnitStatusModel, UnitStatusModel> findAlternativeTarget = null)
        {
            var resolver = new BattleTargetResolver(player, findAlternativeTarget ?? (_ => null), null, null);
            return new CardEffectApplyUseCase(
                player,
                resolver,
                new EnemyPartyModel(new BattleEnemy[0]),
                new System.Random(0));
        }

        private CardData NewCard(int cost, params CardEffectBase[] effects)
        {
            var card = ScriptableObject.CreateInstance<CardData>();
            SetPrivateField(card, "_cost", cost);
            SetPrivateField(card, "_effects", effects);
            return card;
        }

        private void SetPrivateField(object target, string fieldName, object value)
        {
            var field = target.GetType().GetField(fieldName, BindingFlags.Instance | BindingFlags.NonPublic);
            field.SetValue(target, value);
        }
    }
}
