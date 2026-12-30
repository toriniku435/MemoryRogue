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
    /// 対象の決め方: 選ばせずに向ける相手、クリックだけで使うときの狙い先と、倒れていたときの振り直し。トークンの払い戻しも
    /// </summary>
    public sealed class BattleTargetResolverTests
    {
        [Test]
        public void FindFrontOpponent_PrefersThePriorityTargetWhileItLives()
        {
            var player = NewUnit();
            var front = NewUnit();
            var back = NewUnit();
            var living = new List<UnitStatusModel> { front, back };
            var resolver = new BattleTargetResolver(player, null, () => living, () => back);

            Assert.AreSame(back, resolver.FindFrontOpponent());

            living.Remove(back);
            Assert.AreSame(front, resolver.FindFrontOpponent());
        }

        [Test]
        public void FindFrontOpponent_IsNullWithoutLivingOpponents()
        {
            var resolver = new BattleTargetResolver(NewUnit(), null, () => new List<UnitStatusModel>(), null);
            Assert.IsNull(resolver.FindFrontOpponent());
        }

        // 選ぶ余地が無ければその相手、あれば優先ターゲットに向けるときだけ優先ターゲット、そうでなければ選ばせる（null）
        [Test]
        public void ChooseTarget_UsesThePriorityTargetOnlyWhenAsked()
        {
            var player = NewUnit();
            var front = NewUnit();
            var back = NewUnit();
            var living = new List<UnitStatusModel> { front, back };
            var resolver = new BattleTargetResolver(player, null, () => living, () => back);
            var attack = NewCard(new BasicAttackCardEffect(damage: 6));
            var block = NewCard(new BasicBlockCardEffect(blockAmount: 5));

            Assert.AreSame(player, resolver.ChooseTarget(block, usePriority: false));
            Assert.IsNull(resolver.ChooseTarget(attack, usePriority: false));
            Assert.AreSame(back, resolver.ChooseTarget(attack, usePriority: true));

            living.Remove(back);
            Assert.AreSame(front, resolver.ChooseTarget(attack, usePriority: false)); // 1体だけなら選ばせない
        }

        [Test]
        public void Resolve_ReaimsADefeatedTarget_AndKeepsItWhenThereIsNoAlternative()
        {
            var player = NewUnit();
            var defeated = NewUnit();
            var next = NewUnit();
            Defeat(defeated);

            var withAlternative = new BattleTargetResolver(player, _ => next, null, null);
            Assert.AreSame(next, withAlternative.Resolve(defeated));

            var withoutAlternative = new BattleTargetResolver(player, _ => null, null, null);
            Assert.AreSame(defeated, withoutAlternative.Resolve(defeated));

            Assert.AreSame(next, withAlternative.Resolve(next));
        }

        [Test]
        public void AllLivingUnits_PutsThePlayerFirst()
        {
            var player = NewUnit();
            var enemy = NewUnit();
            var resolver = new BattleTargetResolver(player, null, () => new List<UnitStatusModel> { enemy }, null);

            CollectionAssert.AreEqual(new[] { player, enemy }, resolver.AllLivingUnits(enemy));
        }

        // 敵の並びを聞けないとき（テストなど）は、対象だけを足す
        [Test]
        public void AllLivingUnits_FallsBackToTheTargetWithoutTheEnemyList()
        {
            var player = NewUnit();
            var enemy = NewUnit();
            var resolver = new BattleTargetResolver(player, null, null, null);

            CollectionAssert.AreEqual(new[] { player, enemy }, resolver.AllLivingUnits(enemy));
            CollectionAssert.AreEqual(new[] { player }, resolver.AllLivingUnits(player));
        }

        [Test]
        public void TokenModel_PaysRefundsAndCountsWhatWasSpent()
        {
            var wallet = new BattleTokenModel(100);
            Assert.IsTrue(wallet.CanPay(100));
            Assert.IsFalse(wallet.CanPay(101));

            wallet.Pay(60);
            Assert.AreEqual(40, wallet.Tokens);
            Assert.AreEqual(60, wallet.Spent);

            wallet.Refund(60);
            Assert.AreEqual(100, wallet.Tokens);
            Assert.AreEqual(0, wallet.Spent);

            Assert.AreEqual(0, new BattleTokenModel(-5).Tokens);
        }

        private UnitStatusModel NewUnit() => new UnitStatusModel(maxHp: 30, maxStamina: 0);

        private CardData NewCard(CardEffectBase effect)
        {
            var card = ScriptableObject.CreateInstance<CardData>();
            var field = typeof(CardData).GetField("_effects", BindingFlags.Instance | BindingFlags.NonPublic);
            field.SetValue(card, new[] { effect });
            return card;
        }

        private void Defeat(UnitStatusModel unit)
        {
            unit.ChangeHp(HpChangeType.TakePiercingDamage, -unit.CurrentHp);
        }
    }
}
