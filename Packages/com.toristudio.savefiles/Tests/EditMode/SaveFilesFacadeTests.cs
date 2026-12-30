using System.IO;
using System.Text;
using NUnit.Framework;

namespace ToriStudio.SaveFiles.Tests
{
    /// <summary>
    /// SaveFilesFacade のテスト。暗号化と平文が同じフォルダに並び、互いに読み違えないこと。
    /// </summary>
    public sealed class SaveFilesFacadeTests
    {
        private string _directory;
        private SaveFilesFacade _facade;

        [SetUp]
        public void SetUp()
        {
            _directory = Path.Combine(
                Path.GetTempPath(),
                "ToriStudioSaveFilesTests_" + System.Guid.NewGuid().ToString("N"));
            var cipher = new SaveCipher(new byte[] { 9, 8, 7, 6 }, "Tests.", Encoding.ASCII.GetBytes("TEST"));
            _facade = new SaveFilesFacade(new SaveFilesContext(_directory, cipher));
        }

        [TearDown]
        public void TearDown()
        {
            if (Directory.Exists(_directory))
            {
                Directory.Delete(_directory, true);
            }
        }

        [Test]
        public void Encrypted_RoundTrips_AndIsNotPlainText()
        {
            _facade.WriteEncrypted("a.sav", "{\"tokens\":123}");

            Assert.IsTrue(_facade.TryReadEncrypted("a.sav", out var text));
            Assert.AreEqual("{\"tokens\":123}", text);
            Assert.IsFalse(File.ReadAllText(Path.Combine(_directory, "a.sav")).Contains("tokens"));
        }

        [Test]
        public void Plain_RoundTrips_AsReadableText()
        {
            _facade.WritePlain("settings.json", "{\"bgm\":0.5}");

            Assert.IsTrue(_facade.TryReadPlain("settings.json", out var text));
            Assert.AreEqual("{\"bgm\":0.5}", text);
            Assert.AreEqual("{\"bgm\":0.5}", File.ReadAllText(Path.Combine(_directory, "settings.json")));
        }

        [Test]
        public void Delete_RemovesTheFile_AndMissingFilesAreNotRead()
        {
            _facade.WriteEncrypted("a.sav", "x");
            _facade.Delete("a.sav");

            Assert.IsFalse(_facade.TryReadEncrypted("a.sav", out _));
            Assert.IsFalse(_facade.TryReadPlain("none.json", out _));
        }
    }
}
