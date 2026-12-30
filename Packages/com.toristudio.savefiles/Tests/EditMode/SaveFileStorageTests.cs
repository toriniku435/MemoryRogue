using System.IO;
using NUnit.Framework;

namespace ToriStudio.SaveFiles.Tests
{
    /// <summary>
    /// SaveFileStorage のテスト。
    /// </summary>
    public sealed class SaveFileStorageTests
    {
        private string _directory;

        [SetUp]
        public void SetUp()
        {
            _directory = Path.Combine(
                Path.GetTempPath(),
                "ToriStudioSaveFilesTests_" + System.Guid.NewGuid().ToString("N"));
        }

        [TearDown]
        public void TearDown()
        {
            if (Directory.Exists(_directory))
            {
                Directory.Delete(_directory, true);
            }
        }

        // 書き込みは一時ファイル経由。上書きしても一時ファイルは残らない
        [Test]
        public void WriteAtomic_ReplacesWithoutLeavingTempFiles()
        {
            var storage = new SaveFileStorage(_directory);
            storage.WriteAtomic("a.json", "1");
            storage.WriteAtomic("a.json", "2");

            Assert.IsTrue(storage.TryRead("a.json", out var text));
            Assert.AreEqual("2", text);
            Assert.IsFalse(File.Exists(Path.Combine(_directory, "a.json.tmp")));
        }

        [Test]
        public void WriteBytesAtomic_CreatesTheFolder()
        {
            var storage = new SaveFileStorage(_directory);
            storage.WriteBytesAtomic("a.bin", new byte[] { 1, 2, 3 });

            Assert.IsTrue(storage.TryReadBytes("a.bin", out var data));
            CollectionAssert.AreEqual(new byte[] { 1, 2, 3 }, data);
        }

        [Test]
        public void TryRead_IsFalse_WhenMissing()
        {
            var storage = new SaveFileStorage(_directory);

            Assert.IsFalse(storage.Exists("none"));
            Assert.IsFalse(storage.TryRead("none", out _));
            Assert.IsFalse(storage.TryReadBytes("none", out _));
        }

        [Test]
        public void Delete_RemovesTheFile_AndIgnoresAMissingOne()
        {
            var storage = new SaveFileStorage(_directory);
            storage.WriteAtomic("a.json", "1");

            storage.Delete("a.json");
            storage.Delete("a.json");

            Assert.IsFalse(storage.Exists("a.json"));
        }
    }
}
