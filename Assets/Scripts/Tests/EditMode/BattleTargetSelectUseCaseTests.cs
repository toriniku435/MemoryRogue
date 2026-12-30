using System.Collections.Generic;
using System.Reflection;
using NUnit.Framework;
using R3;
using UnityEngine;
using ToriStudio.MemoryRogue.Features.Battle;
using ToriStudio.MemoryRogue.Features.Cards;
using ToriStudio.MemoryRogue.Features.Statuses;
using ToriStudio.MemoryRogue.Features.Units;
using ToriStudio.MemoryRogue.BattleScene.Units;

namespace ToriStudio.MemoryRogue.Tests.EditMode
{
    /// <summary>
    /// 対象を待つカードの対象を選ぶ: 選べる側と生死の判定、選べたときだけ知らせること、選べなければ優先ターゲットに回すこと。
    /// </summary>
    public sealed class BattleTargetSelectUseCaseTests
    {
        private UnitStatusModel _player;
        private UnitStatusModel _enemy;
        private UnitStatusModel _secondEnemy;
        private ReactiveProperty<CardData> _pendingCard;
        private PriorityTargetModel _priorityTarget;
        private List<UnitStatusModel> _selected;
        private BattleTargetSelectUseCase _useCase;

        [SetUp]
        public void SetUp()
        {
            _player = new UnitStatusModel(maxHp: 30, maxStamina: 3);
            _enemy = new UnitStatusModel(maxHp: 30, maxStamina: 0);
            _secondEnemy = new UnitStatusModel(maxHp: 30, maxStamina: 0);
            var living = new List<UnitStatusModel> { _enemy, _secondEnemy };
            _pendingCard = new ReactiveProperty<CardData>();
            _priorityTarget = new PriorityTargetModel(() => living);
            _selected = new List<UnitStatusModel>();
            var resolver = new BattleTargetResolver(_player, null, () => living, () => _priorityTarget.Current);
            _useCase = new BattleTargetSelectUseCase(
                _pendingCard,
                resolver.CanTarget,
                _selected.Add,
                _priorityTarget);
        }

        // 選べる側はカード次第。表示（ハイライト）もこの判定を使う
        [Test]
        public void CanSelectTarget_AllowsOnlyTheSideTheCardActsOn()
        {
            Assert.IsFalse(_useCase.CanSelectTarget(_enemy)); // 選択中のカードが無ければ誰も選べない

            _pendingCard.Value = NewCard(new BasicAttackCardEffect(damage: 6));
            Assert.IsTrue(_useCase.CanSelectTarget(_enemy));
            Assert.IsTrue(_useCase.CanSelectTarget(_secondEnemy)); // 生きている相手なら誰でも
            Assert.IsFalse(_useCase.CanSelectTarget(_player));

            _pendingCard.Value = NewCard(new BasicBlockCardEffect(blockAmount: 5));
            Assert.IsFalse(_useCase.CanSelectTarget(_enemy));
            Assert.IsTrue(_useCase.CanSelectTarget(_player));
        }

        [Test]
        public void DefeatedUnit_CannotBeSelected_NorPicked()
        {
            _pendingCard.Value = NewCard(new BasicAttackCardEffect(damage: 6));
            _enemy.ChangeHp(HpChangeType.TakeAttackDamage, -_enemy.CurrentHp);

            Assert.IsFalse(_useCase.CanSelectTarget(_enemy));
            _useCase.Pick(_enemy);
            Assert.IsEmpty(_selected);
        }

        [Test]
        public void Click_LegalTarget_IsHandedToPiles_AndLeavesThePriorityTargetAlone()
        {
            _pendingCard.Value = NewCard(new BasicAttackCardEffect(damage: 6));

            _useCase.Click(_secondEnemy);

            CollectionAssert.AreEqual(new[] { _secondEnemy }, _selected);
            Assert.IsNull(_priorityTarget.Chosen.CurrentValue);
        }

        // 選べない側をクリックしても Piles には渡らない（選択中のカードはそのまま）
        [Test]
        public void Click_WrongSide_IsNotHandedToPiles()
        {
            _pendingCard.Value = NewCard(new BasicAttackCardEffect(damage: 6));

            _useCase.Click(_player);

            Assert.IsEmpty(_selected);
            Assert.IsNull(_priorityTarget.Chosen.CurrentValue); // プレイヤーは優先ターゲットにもならない
        }

        [Test]
        public void Click_WithoutPendingCard_ChoosesThePriorityTarget()
        {
            _useCase.Click(_secondEnemy);

            Assert.IsEmpty(_selected);
            Assert.AreSame(_secondEnemy, _priorityTarget.Chosen.CurrentValue);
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
