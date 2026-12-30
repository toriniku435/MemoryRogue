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
    /// EnemyActionUseCase のテスト: 停止で減る行動、グリッチの割り込みの差し込み、行動の対象。
    /// </summary>
    public sealed class EnemyActionUseCaseTests
    {
        private UnitStatusModel _player;
        private BattleEnemy _front;
        private BattleEnemy _back;
        private EnemyActionUseCase _useCase;

        [SetUp]
        public void SetUp()
        {
            _player = new UnitStatusModel(maxHp: 100, maxStamina: 3);
            _front = NewEnemy();
            _back = NewEnemy();
            var party = new EnemyPartyModel(new[] { _front, _back });
            var resolver = new BattleTargetResolver(_player, party.FindNextLivingTarget, party.GetLivingStatuses, null);
            var effects = new CardEffectApplyUseCase(_player, resolver, party, new System.Random(0));
            _useCase = new EnemyActionUseCase(_player, party, effects, new System.Random(0));
        }

        [Test]
        public void RollTurnActions_ReturnsThePlan_WhenNothingLimitsIt()
        {
            var first = NewCard(new BasicAttackCardEffect(damage: 5));
            var second = NewCard(new BasicAttackCardEffect(damage: 7));
            _front.SetPlan(new[] { first, second });

            var actions = _useCase.RollTurnActions(_front.Status);
            CollectionAssert.AreEqual(new[] { first, second }, actions.Select(action => action.Card));
            Assert.IsFalse(actions.Any(action => action.TargetsSelf));
        }

        // 停止中は予定があっても1つも動けない
        [Test]
        public void Stun_CutsEveryAction()
        {
            _front.SetPlan(new[] { NewCard(new BasicAttackCardEffect(damage: 5)) });
            _front.Status.StatusEffects.Add(new StunStatusEffect(turns: 1));
            _front.Status.ResolveTurnStartEffects();

            Assert.IsEmpty(_useCase.RollTurnActions(_front.Status));
        }

        // 予告は AllowedActionCount で暗くするので、番で行う数と食い違ってはいけない。予定そのものは減らない
        [TestCase(false, 2)]
        [TestCase(true, 0)]
        public void AllowedActionCount_MatchesWhatTheTurnPlays(bool isStunned, int expected)
        {
            _front.SetPlan(new[]
            {
                NewCard(new BasicAttackCardEffect(damage: 5)),
                NewCard(new BasicAttackCardEffect(damage: 7)),
            });
            if (isStunned)
            {
                _front.Status.StatusEffects.Add(new StunStatusEffect(turns: 1));
            }

            Assert.AreEqual(expected, _front.AllowedActionCount);
            Assert.AreEqual(expected, _useCase.RollTurnActions(_front.Status).Count);
            Assert.AreEqual(2, _front.PlannedCards.CurrentValue.Count);
        }

        // 当たった行動ごとに、その前に割り込みが入る
        [Test]
        public void RollTurnActions_InsertsTheInterruptBeforeEachAction_WhenTheGlitchHits()
        {
            var interrupt = NewCard(new PayHpCardEffect(amount: 10));
            var first = NewCard(new BasicAttackCardEffect(damage: 5));
            var second = NewCard(new BasicAttackCardEffect(damage: 7));
            _front.SetPlan(new[] { first, second });
            _front.Status.StatusEffects.Add(new GlitchStatusEffect(turns: 2, percent: 100, interruptCard: interrupt));

            var actions = _useCase.RollTurnActions(_front.Status);

            CollectionAssert.AreEqual(
                new[] { interrupt, first, interrupt, second },
                actions.Select(action => action.Card));
            CollectionAssert.AreEqual(new[] { true, false, true, false }, actions.Select(action => action.TargetsSelf));
        }

        [Test]
        public void RollTurnActions_InsertsNothing_WhenTheGlitchMisses()
        {
            var interrupt = NewCard(new PayHpCardEffect(amount: 10));
            var attack = NewCard(new BasicAttackCardEffect(damage: 5));
            _front.SetPlan(new[] { attack });
            _front.Status.StatusEffects.Add(new GlitchStatusEffect(turns: 2, percent: 0, interruptCard: interrupt));

            var actions = _useCase.RollTurnActions(_front.Status);
            CollectionAssert.AreEqual(new[] { attack }, actions.Select(action => action.Card));
        }

        [Test]
        public void Execute_SelfAction_HitsTheEnemyItself()
        {
            var action = new EnemyTurnAction(NewCard(new PayHpCardEffect(amount: 10)), targetsSelf: true);
            _useCase.Execute(action, _front.Status);

            Assert.AreEqual(20, _front.Status.CurrentHp);
            Assert.AreEqual(100, _player.CurrentHp);
        }

        [Test]
        public void Execute_Action_AimsAtThePlayer()
        {
            var action = new EnemyTurnAction(NewCard(new BasicAttackCardEffect(damage: 6)), targetsSelf: false);
            _useCase.Execute(action, _front.Status);

            Assert.AreEqual(94, _player.CurrentHp);
        }

        // 味方を狙うカードは一番弱っている味方へ
        [Test]
        public void Execute_AllyCard_HealsTheWeakestAlly()
        {
            _back.Status.ChangeHp(HpChangeType.TakePiercingDamage, -20);

            var action = new EnemyTurnAction(NewCard(new AllyHealCardEffect(healAmount: 15)), targetsSelf: false);
            _useCase.Execute(action, _front.Status);

            Assert.AreEqual(25, _back.Status.CurrentHp);
            Assert.AreEqual(30, _front.Status.CurrentHp);
            Assert.AreEqual(100, _player.CurrentHp);
        }

        private BattleEnemy NewEnemy()
        {
            return new BattleEnemy(
                ScriptableObject.CreateInstance<EnemyData>(),
                new UnitStatusModel(maxHp: 30, maxStamina: 0));
        }

        private CardData NewCard(CardEffectBase effect)
        {
            var card = ScriptableObject.CreateInstance<CardData>();
            var field = typeof(CardData).GetField("_effects", BindingFlags.Instance | BindingFlags.NonPublic);
            field.SetValue(card, new[] { effect });
            return card;
        }
    }
}
