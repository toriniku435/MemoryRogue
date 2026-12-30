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
    /// 手札の枚数の増減と、全体攻撃の当て方（CardEffectApplyUseCase）、全体攻撃の当たり先（EnemyPartyModel）
    /// </summary>
    public sealed class BattleCardUseCaseLimitTests
    {
        [TestCase(0, 0, 5)]
        [TestCase(2, 0, 7)]
        [TestCase(0, 2, 3)]
        public void DrawPlayerCard_DrawsUpToTheHandSizeIncludingStatusEffects(int up, int down, int expected)
        {
            var player = new UnitStatusModel(maxHp: 30, maxStamina: 10);
            if (up > 0)
            {
                player.StatusEffects.Add(new HandSizeUpStatusEffect(turns: 1, amount: up));
            }
            if (down > 0)
            {
                player.StatusEffects.Add(new HandSizeDownStatusEffect(turns: 1, amount: down));
            }
            var hand = new CardPileModel(new CardData[0]);
            var useCase = NewUseCase(player, new CardPileModel(NewCards(10)), hand, new ExecutionQueueModel(3));

            useCase.Draw.Draw();

            Assert.AreEqual(expected, hand.Count);
        }

        // 減らす効果が重なっても、最低1枚は引く
        [Test]
        public void DrawPlayerCard_AlwaysDrawsAtLeastOne()
        {
            var player = new UnitStatusModel(maxHp: 30, maxStamina: 10);
            player.StatusEffects.Add(new HandSizeDownStatusEffect(turns: 1, amount: 99));
            var hand = new CardPileModel(new CardData[0]);
            var useCase = NewUseCase(player, new CardPileModel(NewCards(10)), hand, new ExecutionQueueModel(3));

            useCase.Draw.Draw();

            Assert.AreEqual(1, hand.Count);
        }

        [Test]
        public void ExecuteNextQueuedCard_AreaAttack_HitsEveryLivingOpponent()
        {
            var player = new UnitStatusModel(maxHp: 30, maxStamina: 10);
            var first = new UnitStatusModel(maxHp: 20, maxStamina: 0);
            var second = new UnitStatusModel(maxHp: 20, maxStamina: 0);
            var area = new AreaAttackCardEffect(damage: 7);
            var queue = new ExecutionQueueModel(3);
            queue.TryAdd(new QueuedCard(NewCard(1, area), first));
            var useCase = NewUseCase(player, new CardPileModel(new CardData[0]), new CardPileModel(new CardData[0]), queue,
                () => new[] { first, second });

            useCase.Execute.ExecuteNext();

            Assert.AreEqual(13, first.CurrentHp);
            Assert.AreEqual(13, second.CurrentHp);
        }

        // 当たり先を渡されなければ、全体攻撃も選んだ1体にだけ当たる
        [Test]
        public void ExecuteNextQueuedCard_AreaAttack_WithoutOpponentList_HitsTheChosenTarget()
        {
            var player = new UnitStatusModel(maxHp: 30, maxStamina: 10);
            var target = new UnitStatusModel(maxHp: 20, maxStamina: 0);
            var area = new AreaAttackCardEffect(damage: 7);
            var queue = new ExecutionQueueModel(3);
            queue.TryAdd(new QueuedCard(NewCard(1, area), target));
            var useCase = NewUseCase(
                player,
                new CardPileModel(new CardData[0]),
                new CardPileModel(new CardData[0]),
                queue);

            useCase.Execute.ExecuteNext();

            Assert.AreEqual(13, target.CurrentHp);
        }

        [Test]
        public void GetLivingStatuses_SkipsDefeatedEnemies_InOrder()
        {
            var first = new BattleEnemy(
                ScriptableObject.CreateInstance<EnemyData>(),
                new UnitStatusModel(maxHp: 10, maxStamina: 0));
            var second = new BattleEnemy(
                ScriptableObject.CreateInstance<EnemyData>(),
                new UnitStatusModel(maxHp: 10, maxStamina: 0));
            var third = new BattleEnemy(
                ScriptableObject.CreateInstance<EnemyData>(),
                new UnitStatusModel(maxHp: 10, maxStamina: 0));
            second.Status.ChangeHp(HpChangeType.TakeAttackDamage, -10);
            var party = new EnemyPartyModel(new[] { first, second, third });

            var living = party.GetLivingStatuses();

            Assert.AreEqual(2, living.Count);
            Assert.AreSame(first.Status, living[0]);
            Assert.AreSame(third.Status, living[1]);
        }

        private void SetPrivateField(object target, string fieldName, object value)
        {
            target.GetType().GetField(
                fieldName,
                BindingFlags.Instance | BindingFlags.NonPublic).SetValue(target, value);
        }

        private CardData NewCard(int cost, params CardEffectBase[] effects)
        {
            var card = ScriptableObject.CreateInstance<CardData>();
            SetPrivateField(card, "_cost", cost);
            SetPrivateField(card, "_effects", effects);
            return card;
        }

        private CardData[] NewCards(int count)
        {
            var cards = new CardData[count];
            for (int i = 0; i < count; i++)
            {
                cards[i] = NewCard(1);
            }
            return cards;
        }

        private BattleCardRig NewUseCase(
            UnitStatusModel player,
            CardPileModel deck,
            CardPileModel hand,
            ExecutionQueueModel queue,
            System.Func<IReadOnlyList<UnitStatusModel>> getLivingOpponents = null)
        {
            return new BattleCardRig(
                player,
                deck,
                hand,
                new CardPileModel(new CardData[0]),
                queue,
                new CardSelectionModel(),
                _ => null,
                getLivingOpponents);
        }
    }
}
