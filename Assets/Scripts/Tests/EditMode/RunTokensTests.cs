using NUnit.Framework;
using ToriStudio.MemoryRogue.Features.Run;

namespace ToriStudio.MemoryRogue.Tests.EditMode
{
    /// <summary>
    /// RunTokens のテスト。
    /// </summary>
    public sealed class RunTokensTests
    {
        private RunTokens _repository;

        [SetUp]
        public void SetUp()
        {
            _repository = new RunTokens();
        }

        [Test]
        public void Clear_MakesTheNextCampaignStartUninitialized()
        {
            _repository.Initialize(500);

            _repository.Clear();

            Assert.IsFalse(_repository.IsInitialized);
            Assert.AreEqual(0, _repository.Tokens);
        }

        [Test]
        public void Initialize_SetsTokensAndMarksInitialized()
        {
            _repository.Initialize(500);

            Assert.IsTrue(_repository.IsInitialized);
            Assert.AreEqual(500, _repository.Tokens);
        }

        [Test]
        public void Add_AccumulatesRewards()
        {
            _repository.Initialize(500);

            _repository.Add(100);
            _repository.Add(200);

            Assert.AreEqual(800, _repository.Tokens);
        }

        [Test]
        public void Add_IgnoresZeroAndNegativeAmounts()
        {
            _repository.Initialize(500);

            _repository.Add(0);
            _repository.Add(-100);

            Assert.AreEqual(500, _repository.Tokens);
        }

        [Test]
        public void Add_ClampsInsteadOfOverflowing()
        {
            _repository.Initialize(int.MaxValue - 1);

            _repository.Add(100);

            Assert.AreEqual(int.MaxValue, _repository.Tokens);
        }

        // 購入画面から戻った残りで置き換える
        [Test]
        public void Set_ReplacesWithRemainingTokens()
        {
            _repository.Initialize(500);

            _repository.Set(200);

            Assert.AreEqual(200, _repository.Tokens);
        }

        [Test]
        public void Set_NeverGoesBelowZero()
        {
            _repository.Initialize(500);

            _repository.Set(-1);

            Assert.AreEqual(0, _repository.Tokens);
        }
    }
}
