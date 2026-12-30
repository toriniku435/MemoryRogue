using NUnit.Framework;
using ToriStudio.MemoryRogue.Features.Run;

namespace ToriStudio.MemoryRogue.Tests.EditMode
{
    /// <summary>
    /// RunProgress のテスト。
    /// </summary>
    public sealed class RunProgressTests
    {
        private RunProgress _repository;

        [SetUp]
        public void SetUp()
        {
            _repository = new RunProgress();
        }

        [Test]
        public void Reset_StartsAtTheFirstStage()
        {
            _repository.AdvanceStage();
            _repository.Reset();

            Assert.AreEqual(0, _repository.CurrentStageIndex);
        }

        // バックアップブーストの回数はリザルトの減点に使う。キャンペーンを始め直せば0に戻る
        [Test]
        public void RecordBackupBoost_CountsUp_AndResetClearsIt()
        {
            _repository.RecordBackupBoost();
            _repository.RecordBackupBoost();
            Assert.AreEqual(2, _repository.BackupBoostCount);

            _repository.Reset();
            Assert.AreEqual(0, _repository.BackupBoostCount);
        }

        [Test]
        public void AdvanceStage_MovesOneCellForward()
        {
            _repository.AdvanceStage();
            Assert.AreEqual(1, _repository.CurrentStageIndex);

            _repository.AdvanceStage();
            Assert.AreEqual(2, _repository.CurrentStageIndex);
        }

        // 最後のマスをクリアした時点で踏破。マス数はキャンペーンのアセット次第なので引数で渡す
        [Test]
        public void IsCompleted_IsTrueOnlyAfterClearingTheLastStage()
        {
            Assert.IsFalse(_repository.IsCompleted(stageCount: 2));

            _repository.AdvanceStage();
            Assert.IsFalse(_repository.IsCompleted(stageCount: 2));

            _repository.AdvanceStage();
            Assert.IsTrue(_repository.IsCompleted(stageCount: 2));
        }

        // ステージが0個のキャンペーンは、進みようがないので最初から踏破扱い
        [Test]
        public void IsCompleted_WithNoStages_IsTrue()
        {
            Assert.IsTrue(_repository.IsCompleted(stageCount: 0));
        }
    }
}
