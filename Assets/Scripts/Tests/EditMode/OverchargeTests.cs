using System.Linq;
using System.Reflection;
using NUnit.Framework;
using ToriStudio.MemoryRogue.Features.Cards;
using ToriStudio.MemoryRogue.Features.Statuses;
using ToriStudio.MemoryRogue.Features.Units;

namespace ToriStudio.MemoryRogue.Tests.EditMode
{
    /// <summary>
    /// オーバーチャージ: 最大HPを超えた回復が溜まり、攻撃ダメージを増やし、ダメージをHPより先に（ブロックより後に）肩代わりする
    /// </summary>
    public sealed class OverchargeTests
    {
        [Test]
        public void HealPastMaxHp_StoresTheExcess()
        {
            var player = CreatePlayer();
            player.ChangeHp(HpChangeType.TakeAttackDamage, -5);

            player.ChangeHp(HpChangeType.Heal, 12);

            Assert.AreEqual(100, player.CurrentHp);
            Assert.AreEqual(7, player.StatusEffects.OverchargeValue);
        }

        [Test]
        public void Overcharge_IsCappedAtThirtyPercentOfMaxHp_AndStacks()
        {
            var player = CreatePlayer(200);

            player.ChangeHp(HpChangeType.Heal, 50);
            player.ChangeHp(HpChangeType.Heal, 50);

            Assert.AreEqual(60, player.StatusEffects.OverchargeValue);
        }

        [Test]
        public void WithoutCanOvercharge_NothingIsStored()
        {
            var enemy = new UnitStatusModel(100, 0);

            enemy.ChangeHp(HpChangeType.Heal, 20);

            Assert.AreEqual(0, enemy.StatusEffects.OverchargeValue);
            Assert.IsEmpty(enemy.StatusEffects);
        }

        [Test]
        public void ReversedHeal_StoresNothing()
        {
            var player = CreatePlayer();
            player.StatusEffects.Add(new HealReversalStatusEffect(2));

            player.ChangeHp(HpChangeType.Heal, 10);

            Assert.AreEqual(90, player.CurrentHp);
            Assert.AreEqual(0, player.StatusEffects.OverchargeValue);
        }

        [Test]
        public void EveryFiveStored_AddsOneAttackDamage()
        {
            var player = CreatePlayer();
            player.ChangeHp(HpChangeType.Heal, 14);

            Assert.AreEqual(10 + 2, player.StatusEffects.CalculateDealtValue(DealtValueType.AttackDamage, 10));
            Assert.AreEqual(5, player.StatusEffects.CalculateDealtValue(DealtValueType.Block, 5), "攻撃ダメージ以外には乗らない");
        }

        [Test]
        public void Damage_IsTakenByBlockFirst_ThenOvercharge_ThenHp()
        {
            var player = CreatePlayer();
            player.ChangeHp(HpChangeType.Heal, 10);
            player.StatusEffects.Add(new BlockStatusEffect(4));

            player.ChangeHp(HpChangeType.TakeAttackDamage, -20);

            Assert.AreEqual(0, player.StatusEffects.BlockValue);
            Assert.AreEqual(0, player.StatusEffects.OverchargeValue);
            Assert.AreEqual(94, player.CurrentHp);
        }

        [Test]
        public void PoisonDamage_IsAlsoTakenByOvercharge()
        {
            var player = CreatePlayer();
            player.ChangeHp(HpChangeType.Heal, 10);

            player.ChangeHp(HpChangeType.TakePoisonDamage, -4);

            Assert.AreEqual(6, player.StatusEffects.OverchargeValue);
            Assert.AreEqual(100, player.CurrentHp);
        }

        [Test]
        public void InstantKill_IgnoresOvercharge()
        {
            var player = CreatePlayer();
            player.ChangeHp(HpChangeType.Heal, 10);

            player.ChangeHp(HpChangeType.InstantKill, -player.CurrentHp);

            Assert.AreEqual(0, player.CurrentHp);
        }

        [Test]
        public void SpentOvercharge_IsRemovedAtTheNextCleanup()
        {
            var player = CreatePlayer();
            player.ChangeHp(HpChangeType.Heal, 3);
            player.ChangeHp(HpChangeType.TakeAttackDamage, -3);

            player.ResolveTurnEndEffects();

            Assert.IsFalse(player.StatusEffects.Any(e => e.Id == OverchargeStatusEffect.EffectId));
        }

        // ターン終了のフックの中で一覧に効果が加わっても、列挙が壊れない
        [Test]
        public void RegenerationAtFullHp_OnTurnEnd_StoresOvercharge_WithoutThrowing()
        {
            var player = CreatePlayer();
            player.StatusEffects.Add(new RegenerationStatusEffect(5));

            Assert.DoesNotThrow(() => player.ResolveTurnEndEffects());

            Assert.AreEqual(5, player.StatusEffects.OverchargeValue);
        }

        [Test]
        public void HealCardAtFullHp_ThenAttack_DealsTheBonus()
        {
            var player = CreatePlayer();
            var enemy = new UnitStatusModel(100, 0);
            var heal = new BasicHealCardEffect(healAmount: 25);
            var attack = new BasicAttackCardEffect(damage: 6);

            heal.Execute(player, player);
            attack.Execute(player, enemy);

            Assert.AreEqual(25, player.StatusEffects.OverchargeValue);
            Assert.AreEqual(100 - (6 + 5), enemy.CurrentHp);
        }

        private void SetPrivateField(object target, string fieldName, object value)
        {
            var field = target.GetType().GetField(fieldName, BindingFlags.NonPublic | BindingFlags.Instance);
            Assert.IsNotNull(field, $"{target.GetType().Name} に {fieldName} が見つかりません");
            field.SetValue(target, value);
        }

        private UnitStatusModel CreatePlayer(int maxHp = 100)
        {
            return new UnitStatusModel(maxHp, 0) { CanOvercharge = true };
        }
    }
}
