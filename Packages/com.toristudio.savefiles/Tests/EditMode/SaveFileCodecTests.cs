using System.IO;
using System.Text;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace ToriStudio.SaveFiles.Tests
{
    /// <summary>
    /// SaveFileCodec のテスト。
    /// </summary>
    public sealed class SaveFileCodecTests
    {
        private string _directory;
        private SaveFileStorage _storage;
        private SaveFileCodec _codec;

        [SetUp]
        public void SetUp()
        {
            _directory = Path.Combine(
                Path.GetTempPath(),
                "ToriStudioSaveFilesTests_" + System.Guid.NewGuid().ToString("N"));
            _storage = new SaveFileStorage(_directory);
            _codec = new SaveFileCodec(_storage, new SaveCipher(new byte[] { 9, 8, 7, 6 }, "Tests.", Encoding.ASCII.GetBytes("TEST")));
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
        public void WriteThenRead_RoundTrips_AndIsNotPlainText()
        {
            _codec.Write("a.sav", "{\"tokens\":123}");

            Assert.IsTrue(_codec.TryReadJson("a.sav", out var json));
            Assert.AreEqual("{\"tokens\":123}", json);
            Assert.IsFalse(File.ReadAllText(Path.Combine(_directory, "a.sav")).Contains("tokens"));
        }

        // 書き換えられたファイルは読まない
        [Test]
        public void TamperedFile_IsNotRead()
        {
            _codec.Write("a.sav", "{\"tokens\":123}");
            _storage.TryReadBytes("a.sav", out var data);
            data[data.Length / 2] ^= 0x01;
            _storage.WriteBytesAtomic("a.sav", data);

            LogAssert.Expect(LogType.Error, new System.Text.RegularExpressions.Regex("a.sav"));
            Assert.IsFalse(_codec.TryReadJson("a.sav", out _));
        }
    }
}
