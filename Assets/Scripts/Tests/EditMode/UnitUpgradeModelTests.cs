using NUnit.Framework;
using R3;
using ToriStudio.MemoryRogue.Features.Run;
using ToriStudio.MemoryRogue.Window.UnitUpgrade.Models;

namespace ToriStudio.MemoryRogue.Tests.EditMode
{
    /// <summary>
    /// UnitUpgradeModel のテスト。
    /// </summary>
    public sealed class UnitUpgradeModelTests
    {
        // 計算そのものを確かめるための決まり（アセットの調整に左右されないよう、ここで作る）
        private static readonly UnitUpgradeRule Rule = new UnitUpgradeRule(
            hp: new UpgradeStatRule(baseValue: 100, step: 20, limit: 300, baseCost: 40, costPerLevel: 10),
            memory: new UpgradeStatRule(baseValue: 10, step: 1, limit: 15, baseCost: 60, costPerLevel: 40));

        [Test]
        public void UpgradeHp_PaysTheCostAndRaisesByOneStep()
        {
            var model = NewModel(1000);
            int cost = model.HpCost;

            Assert.IsTrue(model.TryUpgradeHp());

            Assert.AreEqual(1000 - cost, model.Tokens);
            Assert.AreEqual(100 + Rule.Hp.Step, model.Hp);
            Assert.AreEqual(1, model.HpLevel);
        }

        // 段が上がるほど高くなる
        [Test]
        public void Cost_RisesWithTheLevel()
        {
            var model = NewModel(10000);
            int first = model.HpCost;
            model.TryUpgradeHp();

            Assert.Greater(model.HpCost, first);
            Assert.AreEqual(Rule.Hp.BaseCost + Rule.Hp.CostPerLevel, model.HpCost);
        }

        [Test]
        public void CannotUpgrade_WithoutEnoughTokens()
        {
            var model = NewModel(Rule.Hp.BaseCost - 1);

            Assert.IsFalse(model.CanUpgradeHp);
            Assert.IsFalse(model.TryUpgradeHp());
            Assert.AreEqual(100, model.Hp);
            Assert.AreEqual(Rule.Hp.BaseCost - 1, model.Tokens);
        }

        // 上限（HP300・メモリー15）で止まる
        [Test]
        public void StopsAtTheLimits()
        {
            var model = NewModel(100000);
            while (model.TryUpgradeHp())
            {
            }
            while (model.TryUpgradeMemory())
            {
            }

            Assert.AreEqual(Rule.Hp.Limit, model.Hp);
            Assert.AreEqual(Rule.Memory.Limit, model.Memory);
            Assert.IsTrue(model.IsHpMaxed);
            Assert.IsTrue(model.IsMemoryMaxed);
            Assert.AreEqual(model.HpMaxLevel, model.HpLevel);
            Assert.AreEqual(model.MemoryMaxLevel, model.MemoryLevel);
        }

        // 全段の合計（バランスの前提。値段を変えたらここも見直す）
        [Test]
        public void TotalCostToMaxBoth_Is1550()
        {
            var model = NewModel(100000);
            while (model.TryUpgradeHp())
            {
            }
            while (model.TryUpgradeMemory())
            {
            }

            Assert.AreEqual(100000 - 850 - 700, model.Tokens);
        }

        // 強化済みの状態から始めても、段は強化していない値から数える
        [Test]
        public void Level_CountsFromTheBaseValues()
        {
            var model = NewModel(1000, hp: 160, memory: 12);

            Assert.AreEqual(3, model.HpLevel);
            Assert.AreEqual(2, model.MemoryLevel);
            Assert.AreEqual(Rule.Hp.BaseCost + Rule.Hp.CostPerLevel * 3, model.HpCost);
        }

        [Test]
        public void Changed_FiresOnlyWhenUpgraded()
        {
            var model = NewModel(Rule.Hp.BaseCost);
            int changed = 0;
            model.Changed.Subscribe(_ => changed++);

            model.TryUpgradeMemory(); // 払えない
            model.TryUpgradeHp();

            Assert.AreEqual(1, changed);
        }

        // 上げた分は仮のもので、確定した値は反映するまで変わらない
        [Test]
        public void Upgrade_IsPendingUntilApplied()
        {
            var model = NewModel(1000);
            Assert.IsFalse(model.IsDirty);

            model.TryUpgradeHp();

            Assert.IsTrue(model.IsDirty);
            Assert.AreEqual(1000, model.AppliedTokens);
            Assert.AreEqual(100, model.AppliedHp);
            Assert.AreEqual(1000 - Rule.Hp.BaseCost, model.Tokens);
        }

        [Test]
        public void Apply_CommitsThePendingUpgrades()
        {
            var model = NewModel(1000);
            model.TryUpgradeHp();
            model.TryUpgradeMemory();

            Assert.IsTrue(model.Apply());

            Assert.IsFalse(model.IsDirty);
            Assert.AreEqual(model.Tokens, model.AppliedTokens);
            Assert.AreEqual(100 + Rule.Hp.Step, model.AppliedHp);
            Assert.AreEqual(10 + Rule.Memory.Step, model.AppliedMemory);
        }

        [Test]
        public void Apply_WithNothingPending_ReturnsFalse()
        {
            Assert.IsFalse(NewModel(1000).Apply());
        }

        // 破棄すると、払ったトークンも含めて確定した値に戻る（次の1段の値段も戻る）
        [Test]
        public void Discard_ReturnsToTheAppliedValues()
        {
            var model = NewModel(1000);
            model.TryUpgradeHp();
            model.TryUpgradeHp();

            model.Discard();

            Assert.IsFalse(model.IsDirty);
            Assert.AreEqual(1000, model.Tokens);
            Assert.AreEqual(100, model.Hp);
            Assert.AreEqual(Rule.Hp.BaseCost, model.HpCost);
        }

        private UnitUpgradeModel NewModel(int tokens, int hp = 100, int memory = 10)
        {
            return new UnitUpgradeModel(tokens, hp, memory, Rule);
        }
    }
}
