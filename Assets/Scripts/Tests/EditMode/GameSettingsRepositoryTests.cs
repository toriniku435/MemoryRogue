using System.IO;
using NUnit.Framework;
using ToriStudio.MemoryRogue.Common.PackageImpl.LocalData;
using ToriStudio.MemoryRogue.Common.Settings;

namespace ToriStudio.MemoryRogue.Tests.EditMode
{
    /// <summary>
    /// 設定ファイル（settings.json）の読み書き（編集のほうは GameOptionsTests）
    /// </summary>
    public sealed class GameSettingsRepositoryTests
    {
        private string _folder;

        [SetUp]
        public void SetUp()
        {
            _folder = Path.Combine(Path.GetTempPath(), "L2CR_SettingsTest_" + System.Guid.NewGuid().ToString("N"));
        }

        [TearDown]
        public void TearDown()
        {
            if (Directory.Exists(_folder))
            {
                Directory.Delete(_folder, true);
            }
        }

        [Test]
        public void Repository_RoundTripsTheBattleSpeed()
        {
            var repository = new GameSettingsRepository(TestSaveStores.Plain(_folder));
            repository.Data.SetBattleSpeed(2.5f);
            repository.Save();

            var reloaded = new GameSettingsRepository(TestSaveStores.Plain(_folder));
            reloaded.Load();
            Assert.AreEqual(2.5f, reloaded.Data.BattleSpeed, 0.0001f);
            StringAssert.Contains(
                "battleSpeed",
                File.ReadAllText(Path.Combine(_folder, GameSettingsRepository.FileName)),
                "人が読める JSON のまま");
        }

        [Test]
        public void Repository_StartsFromTheDefaults_WhenTheFileIsMissingBrokenOrTooNew()
        {
            var repository = new GameSettingsRepository(TestSaveStores.Plain(_folder));
            repository.Load();
            Assert.AreEqual(GameSettings.DefaultBattleSpeed, repository.Data.BattleSpeed, 0.0001f, "ファイルが無い");

            Directory.CreateDirectory(_folder);
            File.WriteAllText(Path.Combine(_folder, GameSettingsRepository.FileName), "{ not json");
            UnityEngine.TestTools.LogAssert.Expect(
                UnityEngine.LogType.Warning,
                new System.Text.RegularExpressions.Regex("保存データが読めません"));
            repository.Load();
            Assert.AreEqual(GameSettings.DefaultBattleSpeed, repository.Data.BattleSpeed, 0.0001f, "壊れている");

            File.WriteAllText(
                Path.Combine(_folder, GameSettingsRepository.FileName),
                "{\"version\":99,\"battleSpeed\":3}");
            repository.Load();
            Assert.AreEqual(GameSettings.DefaultBattleSpeed, repository.Data.BattleSpeed, 0.0001f, "新しすぎる版は読まない");
        }

        [Test]
        public void Repository_ClampsAnOutOfRangeValue()
        {
            Directory.CreateDirectory(_folder);
            File.WriteAllText(
                Path.Combine(_folder, GameSettingsRepository.FileName),
                "{\"version\":1,\"battleSpeed\":50}");
            var repository = new GameSettingsRepository(TestSaveStores.Plain(_folder));

            repository.Load();
            Assert.AreEqual(GameSettings.MaxBattleSpeed, repository.Data.BattleSpeed, 0.0001f);
        }
    }
}
