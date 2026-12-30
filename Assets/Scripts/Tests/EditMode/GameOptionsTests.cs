using System.IO;
using NUnit.Framework;
using R3;
using ToriStudio.LocalData;
using ToriStudio.MemoryRogue.Common.PackageImpl.LocalData;
using ToriStudio.MemoryRogue.Common.Settings;
using ToriStudio.MemoryRogue.Window.Options.Models;

namespace ToriStudio.MemoryRogue.Tests.EditMode
{
    /// <summary>
    /// オプション（タイトル・バトル共通）の編集（GameOptionsModel）と、増えた設定項目の settings.json への読み書き
    /// </summary>
    public sealed class GameOptionsTests
    {
        private static readonly string[] Locales = { "en", "ja" };

        private string _folder;
        private LocalDataFacade _localData;

        private GameSettings Settings => _localData.Settings();

        [SetUp]
        public void SetUp()
        {
            _folder = Path.Combine(Path.GetTempPath(), "L2CR_GameOptionsTest_" + System.Guid.NewGuid().ToString("N"));
            _localData = TestSaveStores.CreateLocalData(_folder);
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
        public void Model_IsDirtyOnlyAfterAChange_AndSnapsVolumes()
        {
            var model = NewModel();
            Assert.IsFalse(model.IsDirty);

            model.SetBgmVolume(0.42f);
            Assert.AreEqual(0.4f, model.BgmVolume, 0.0001f, "5% 刻みに丸める");
            Assert.IsTrue(model.IsDirty);

            model.SetBgmVolume(1f);
            Assert.IsFalse(model.IsDirty, "元に戻せば変更なし");

            model.SetFullscreen(false);
            Assert.IsTrue(model.IsDirty);
        }

        // 言語は端まで行くと反対の端へ戻る。知らない言語で開いたら先頭の言語として扱う
        [Test]
        public void Model_StepsThroughLocales()
        {
            var model = NewModel("ja");
            model.StepLocale(1);
            Assert.AreEqual("en", model.LocaleCode);
            model.StepLocale(-1);
            Assert.AreEqual("ja", model.LocaleCode);
            model.StepLocale(-1);
            Assert.AreEqual("en", model.LocaleCode);

            Assert.AreEqual("en", NewModel("fr").LocaleCode);
        }

        // 「デフォルトに戻す」は言語を変えない
        [Test]
        public void Model_ResetToDefault_KeepsTheLanguage()
        {
            var model = new GameOptionsModel(0.3f, 0.2f, 2f, Locales, "en", false);
            Assert.IsFalse(model.IsDefault);

            model.ResetToDefault();
            Assert.IsTrue(model.IsDefault);
            Assert.AreEqual(GameSettings.DefaultVolume, model.BgmVolume, 0.0001f);
            Assert.AreEqual(GameSettings.DefaultFullscreen, model.Fullscreen);
            Assert.AreEqual("en", model.LocaleCode);
        }

        [Test]
        public void Model_SnapsTheBattleSpeed_AndStaysInRange()
        {
            var model = NewModel();
            model.SetBattleSpeed(1.37f);
            Assert.AreEqual(1.25f, model.BattleSpeed, 0.0001f);
            model.SetBattleSpeed(10f);
            Assert.AreEqual(GameSettings.MaxBattleSpeed, model.BattleSpeed, 0.0001f);
            model.SetBattleSpeed(0f);
            Assert.AreEqual(GameSettings.MinBattleSpeed, model.BattleSpeed, 0.0001f);
        }

        // 編集しても、反映するまで設定そのものは変わらない
        [Test]
        public void Model_DoesNotTouchTheSettings()
        {
            Settings.SetBattleSpeed(2f);
            var model = new GameOptionsModel(1f, 1f, Settings.BattleSpeed, Locales, "ja", true);
            int changed = 0;
            model.Changed.Subscribe(_ => changed++);

            model.ResetToDefault();
            model.SetBgmVolume(0.5f);

            Assert.AreEqual(2, changed);
            Assert.IsTrue(model.IsDirty);
            Assert.AreEqual(2f, Settings.BattleSpeed, 0.0001f);
            Assert.AreEqual(GameSettings.DefaultVolume, Settings.BgmVolume, 0.0001f);
        }

        [Test]
        public void Settings_RoundTripTheNewFields()
        {
            Settings.SetBgmVolume(0.35f);
            Settings.SetSeVolume(0.6f);
            Settings.SetLocaleCode("en");
            Settings.SetFullscreen(false);
            Settings.SetHasSeenTutorial(true);
            _localData.SaveSettings();

            _localData = TestSaveStores.CreateLocalData(_folder);

            Assert.AreEqual(0.35f, Settings.BgmVolume, 0.0001f);
            Assert.AreEqual(0.6f, Settings.SeVolume, 0.0001f);
            Assert.AreEqual("en", Settings.LocaleCode);
            Assert.IsFalse(Settings.Fullscreen);
            Assert.IsTrue(Settings.HasSeenTutorial);
        }

        // 版 1 の設定ファイル（戦闘スピードだけ）は、増えた項目を既定値で読む
        [Test]
        public void Settings_Version1_ReadsDefaultsForTheNewFields()
        {
            Directory.CreateDirectory(_folder);
            File.WriteAllText(
                Path.Combine(_folder, GameSettingsRepository.FileName),
                "{\"version\":1,\"battleSpeed\":2}");

            _localData = TestSaveStores.CreateLocalData(_folder);
            Assert.AreEqual(2f, Settings.BattleSpeed, 0.0001f);
            Assert.AreEqual(1f, Settings.BgmVolume, 0.0001f);
            Assert.AreEqual("", Settings.LocaleCode);
            Assert.IsTrue(Settings.Fullscreen);
            Assert.IsFalse(Settings.HasSeenTutorial);
        }

        [Test]
        public void Repository_ClampsVolumes()
        {
            Settings.SetBgmVolume(1.5f);
            Settings.SetSeVolume(-1f);
            Assert.AreEqual(1f, Settings.BgmVolume);
            Assert.AreEqual(0f, Settings.SeVolume);
        }

        private GameOptionsModel NewModel(string locale = "ja")
        {
            return new GameOptionsModel(1f, 1f, 1f, Locales, locale, true);
        }
    }
}
