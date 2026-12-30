using NUnit.Framework;
using ToriStudio.MemoryRogue.Features.Run;

namespace ToriStudio.MemoryRogue.Tests.EditMode
{
    /// <summary>
    /// RunUnit のテスト。
    /// </summary>
    public sealed class RunUnitTests
    {
        private RunUnit _repository;

        [SetUp]
        public void SetUp()
        {
            _repository = new RunUnit();
        }

        [Test]
        public void Initialize_ThenSet_KeepsTheUpgradedValues()
        {
            _repository.Initialize(100, 10);
            _repository.Set(160, 12);

            Assert.IsTrue(_repository.IsInitialized);
            Assert.AreEqual(160, _repository.MaxHp);
            Assert.AreEqual(12, _repository.MaxMemory);
        }

        [Test]
        public void CreateStatus_StartsFull()
        {
            _repository.Initialize(160, 12);

            var status = _repository.CreateStatus();

            Assert.AreEqual(160, status.MaxHp);
            Assert.AreEqual(160, status.CurrentHp);
            Assert.AreEqual(12, status.MaxStamina);
            Assert.AreEqual(12, status.Stamina.CurrentValue);
        }

        // キャンペーンを始め直すと、マップが初期値を配り直せるように未初期化へ戻る
        [Test]
        public void Clear_MakesTheNextCampaignStartUninitialized()
        {
            _repository.Initialize(100, 10);

            _repository.Clear();

            Assert.IsFalse(_repository.IsInitialized);
        }
    }
}
