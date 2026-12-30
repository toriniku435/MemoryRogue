using NUnit.Framework;
using ToriStudio.MemoryRogue.Features.Statuses;
using ToriStudio.MemoryRogue.Features.Units;

namespace ToriStudio.MemoryRogue.Tests.EditMode
{
    /// <summary>
    /// PoisonResistanceStatusEffect のテスト。
    /// </summary>
    public sealed class PoisonResistanceStatusEffectTests
    {
        [Test]
        public void ReducesPoisonDamageByItsValue()
        {
            var owner = new UnitStatusModel(maxHp: 30, maxStamina: 3);
            owner.StatusEffects.Add(new PoisonResistanceStatusEffect(2));
            owner.StatusEffects.Add(new PoisonStatusEffect(5));

            owner.ResolveTurnEndEffects();

            Assert.AreEqual(27, owner.CurrentHp); // 5 - 2 = 3
        }

        // 軽減量が毒量以上なら無効化される(回復側に振れることはない)
        [Test]
        public void ResistanceAtOrAbovePoison_NegatesTheDamage()
        {
            var owner = new UnitStatusModel(maxHp: 30, maxStamina: 3);
            owner.StatusEffects.Add(new PoisonResistanceStatusEffect(5));
            owner.StatusEffects.Add(new PoisonStatusEffect(5));

            owner.ResolveTurnEndEffects();

            Assert.AreEqual(30, owner.CurrentHp);
        }

        // 毒にだけ効く。通常の被弾は素通しする
        [Test]
        public void DoesNotReduceOrdinaryDamage()
        {
            var owner = new UnitStatusModel(maxHp: 30, maxStamina: 3);
            owner.StatusEffects.Add(new PoisonResistanceStatusEffect(3));

            owner.ChangeHp(HpChangeType.TakeAttackDamage, -10);

            Assert.AreEqual(20, owner.CurrentHp);
        }

        // 永続効果なのでターンをまたいでも消えない
        [Test]
        public void SurvivesTurnCleanup()
        {
            var owner = new UnitStatusModel(maxHp: 30, maxStamina: 3);
            owner.StatusEffects.Add(new PoisonResistanceStatusEffect(2));

            owner.ResolveTurnStartEffects();
            owner.ResolveTurnEndEffects();

            Assert.AreEqual(1, owner.StatusEffects.Count);
            Assert.IsFalse(owner.StatusEffects[0].IsExpired);
        }

        // 永続効果なので、重ね掛けは大きい方を残す(StatusEffectBaseの既定動作)
        [Test]
        public void OnDuplicated_KeepsTheLargerValue()
        {
            var owner = new UnitStatusModel(maxHp: 30, maxStamina: 3);
            owner.StatusEffects.Add(new PoisonResistanceStatusEffect(1));
            owner.StatusEffects.Add(new PoisonResistanceStatusEffect(2));
            owner.StatusEffects.Add(new PoisonResistanceStatusEffect(1));

            Assert.AreEqual(1, owner.StatusEffects.Count);
            Assert.AreEqual(2, owner.StatusEffects[0].Value);
        }
    }
}
