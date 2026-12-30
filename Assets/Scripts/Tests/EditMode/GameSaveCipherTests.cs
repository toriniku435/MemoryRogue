using System;
using NUnit.Framework;
using ToriStudio.MemoryRogue.Common.PackageImpl.SaveFiles;

namespace ToriStudio.MemoryRogue.Tests.EditMode
{
    /// <summary>
    /// 鍵がパッケージにする前と同じであること。プレイヤーの手元にあるセーブが読めなくならないよう、
    /// パッケージにする前の SaveCipher.Default で暗号化したバイト列を固定で持ち、今の鍵で読めるか確かめる
    /// </summary>
    public sealed class GameSaveCipherTests
    {
        private const string BlobFromBeforePackaging =
            "TDJDUgHsf27lqn+sIF3tmK+EYh+SQXmcgb80Sjapev1o5FbDt2un54laf9yvrNxi3BM2qz5BtLst26QuvdTH+x3UQNKNnReqsHvY0smD6RiRVSjlF6LQl3n/SOdOrz5VFb9zTmwEOHnQpLDfDFVMvR9BjD8B";

        [Test]
        public void Default_ReadsAFileWrittenBeforePackaging()
        {
            Assert.IsTrue(GameSaveCipher.Default.TryDecrypt(
                Convert.FromBase64String(BlobFromBeforePackaging),
                out var text));
            Assert.AreEqual("{\"golden\":\"L2CR save compatibility\",\"version\":1}", text);
        }

        [Test]
        public void Default_WritesTheL2crMagic()
        {
            var data = GameSaveCipher.Default.Encrypt("x");

            Assert.AreEqual("L2CR", System.Text.Encoding.ASCII.GetString(data, 0, 4));
        }
    }
}
