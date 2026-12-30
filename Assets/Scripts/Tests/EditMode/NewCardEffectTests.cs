using System.Reflection;
using NUnit.Framework;
using ToriStudio.MemoryRogue.Features.Cards;
using ToriStudio.MemoryRogue.Features.Statuses;
using ToriStudio.MemoryRogue.Features.Units;

namespace ToriStudio.MemoryRogue.Tests.EditMode
{
    /// <summary>
    /// 貫通・HP比例・とどめの一撃・HPの代償・全体攻撃・ターン数で切れる効果を付けるカード効果
    /// </summary>
    public sealed class NewCardEffectTests
    {
        [Test]
        public void PiercingAttack_IgnoresBlock()
        {
            var user = NewUnit();
            var target = NewUnit();
            target.StatusEffects.Add(new BlockStatusEffect(10));

            new PiercingAttackCardEffect(damage: 4).Execute(user, target);

            Assert.AreEqual(36, target.CurrentHp);
            Assert.AreEqual(10, target.StatusEffects[0].Value); // ブロックは減らない
        }

        // 貫通しても、与える側の強化は乗る
        [Test]
        public void PiercingAttack_StillGetsStrength()
        {
            var user = NewUnit();
            user.StatusEffects.Add(new StrengthStatusEffect(2));
            var target = NewUnit();

            new PiercingAttackCardEffect(damage: 4).Execute(user, target);

            Assert.AreEqual(34, target.CurrentHp);
        }

        [Test]
        public void HpRatioAttack_DealsPercentOfUsersCurrentHp_RoundedDown()
        {
            var user = NewUnit(maxHp: 50);
            user.ChangeHp(HpChangeType.TakeAttackDamage, -11); // 39
            var target = NewUnit();

            new HpRatioAttackCardEffect(percent: 25).Execute(user, target);

            Assert.AreEqual(31, target.CurrentHp); // 39 * 25% = 9.75 → 9
        }

        // 追加が乗るのは、今のHPが最大の半分ちょうどから下。最大HPが奇数なら、半分を超えない一番大きい値から
        [TestCase(40, 21, 6)]
        [TestCase(40, 20, 16)]
        [TestCase(40, 40, 6)]
        [TestCase(41, 21, 6)]
        [TestCase(41, 20, 16)]
        public void FinishingAttack_AddsBonusAtHalfHpOrBelow(int maxHp, int currentHp, int expectedDamage)
        {
            var target = NewUnit(maxHp);
            target.ChangeHp(HpChangeType.TakeAttackDamage, currentHp - maxHp);

            new FinishingAttackCardEffect(damage: 6, additionalDamage: 10).Execute(NewUnit(), target);

            Assert.AreEqual(currentHp - expectedDamage, target.CurrentHp);
        }

        // 貫通ではないので、追加ダメージもブロックで減る
        [Test]
        public void FinishingAttack_BonusIsAbsorbedByBlock()
        {
            var target = NewUnit();
            target.ChangeHp(HpChangeType.TakeAttackDamage, -20);
            target.StatusEffects.Add(new BlockStatusEffect(10));

            new FinishingAttackCardEffect(damage: 6, additionalDamage: 10).Execute(NewUnit(), target);

            Assert.AreEqual(14, target.CurrentHp);
        }

        [Test]
        public void HpRatioBlock_GivesPercentOfUsersCurrentHpAsBlock()
        {
            var user = NewUnit(maxHp: 40);

            new HpRatioBlockCardEffect(percent: 25).Execute(user, NewUnit());

            Assert.AreEqual(10, user.StatusEffects[0].Value);
        }

        // 代償のHPはブロックでは減らせない
        [Test]
        public void PayHp_IsNotAbsorbedByBlock()
        {
            var user = NewUnit();
            user.StatusEffects.Add(new BlockStatusEffect(10));

            new PayHpCardEffect(amount: 8).Execute(user, user);

            Assert.AreEqual(32, user.CurrentHp);
        }

        // 代償で倒れることはない（HPは1で止まる）
        [Test]
        public void PayHp_NeverDropsBelowOne()
        {
            var user = NewUnit();
            user.ChangeHp(HpChangeType.TakeAttackDamage, -35); // 5

            new PayHpCardEffect(amount: 8).Execute(user, user);

            Assert.AreEqual(1, user.CurrentHp);
        }

        [Test]
        public void AreaAttack_TargetsAllOpponents_OtherEffectsDoNot()
        {
            Assert.IsTrue(new AreaAttackCardEffect(damage: 0).TargetsAllOpponents);
            Assert.IsTrue(new AreaAttackCardEffect(damage: 0).TargetsOpponent);
            Assert.IsFalse(new BasicAttackCardEffect(damage: 0).TargetsAllOpponents);
        }

        [Test]
        public void StunCard_PutsStunOnTheTarget()
        {
            var user = NewUnit();
            var target = NewUnit();

            new StunCardEffect(turns: 1).Execute(user, target);

            Assert.AreEqual(0, user.StatusEffects.Count);
            Assert.IsInstanceOf<StunStatusEffect>(target.StatusEffects[0]);
        }

        [Test]
        public void HealReversalCard_PutsTheEffectOnTheTarget()
        {
            var user = NewUnit();
            var target = NewUnit();

            new HealReversalCardEffect(turns: 1).Execute(user, target);

            Assert.IsInstanceOf<HealReversalStatusEffect>(target.StatusEffects[0]);
            Assert.IsFalse(new HealReversalCardEffect(turns: 1).TargetsAllOpponents);
        }

        // 手札を減らす効果は、大きな効果の代償として使用者自身に付く
        [Test]
        public void HandSizeDownCard_PutsTheEffectOnTheUser()
        {
            var user = NewUnit();
            var target = NewUnit();
            var effect = new HandSizeDownCardEffect(turns: 2, amount: 0);
            typeof(HandSizeDownCardEffect).GetField(
                "_amount",
                BindingFlags.Instance | BindingFlags.NonPublic).SetValue(effect, 2);

            effect.Execute(user, target);

            Assert.AreEqual(3, user.StatusEffects.CalculateLimit(StatLimitType.HandSize, 5));
            Assert.AreEqual(0, target.StatusEffects.Count);
            Assert.IsFalse(effect.TargetsOpponent);
        }

        private UnitStatusModel NewUnit(int maxHp = 40) => new UnitStatusModel(maxHp: maxHp, maxStamina: 10);
    }
}
