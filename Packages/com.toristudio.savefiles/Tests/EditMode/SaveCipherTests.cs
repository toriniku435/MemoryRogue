using System;
using System.Text;
using NUnit.Framework;

namespace ToriStudio.SaveFiles.Tests
{
    /// <summary>
    /// SaveCipher のテスト。
    /// </summary>
    public sealed class SaveCipherTests
    {
        private static readonly byte[] Secret = { 10, 20, 30, 40, 50, 60, 70, 80 };
        private static readonly byte[] Magic = Encoding.ASCII.GetBytes("TEST");

        // 暗号化して戻すと元の文字列になる。IV が毎回変わるので、同じ中身でも毎回違うバイト列になる
        [Test]
        public void RoundTrips_WithAFreshIvEachTime()
        {
            var cipher = Create();
            var a = cipher.Encrypt("{\"hello\":1}");
            var b = cipher.Encrypt("{\"hello\":1}");

            CollectionAssert.AreNotEqual(a, b);
            Assert.IsTrue(cipher.TryDecrypt(a, out var text));
            Assert.AreEqual("{\"hello\":1}", text);
        }

        [Test]
        public void Encrypt_StartsWithTheMagic()
        {
            var data = Create().Encrypt("x");

            Assert.AreEqual("TEST", Encoding.ASCII.GetString(data, 0, SaveCipher.MagicSize));
        }

        [Test]
        public void TryDecrypt_RejectsEveryFlippedByte()
        {
            var cipher = Create();
            var data = cipher.Encrypt("{\"tokens\":100}");

            for (int i = 0; i < data.Length; i++)
            {
                var tampered = (byte[])data.Clone();
                tampered[i] ^= 0x01;
                Assert.IsFalse(cipher.TryDecrypt(tampered, out _), $"byte {i}");
            }
        }

        [Test]
        public void TryDecrypt_RejectsAnotherSecret()
        {
            var other = new SaveCipher(new byte[] { 1, 2, 3, 4 }, "Tests.", Magic);

            Assert.IsFalse(Create().TryDecrypt(other.Encrypt("x"), out _));
        }

        // 鍵を作る文字列が違えば、鍵の元が同じでも別の鍵になる
        [Test]
        public void TryDecrypt_RejectsAnotherKeyContext()
        {
            var other = new SaveCipher(Secret, "Other.", Magic);

            Assert.IsFalse(Create().TryDecrypt(other.Encrypt("x"), out _));
        }

        [Test]
        public void TryDecrypt_RejectsAnotherMagic()
        {
            var other = new SaveCipher(Secret, "Tests.", Encoding.ASCII.GetBytes("ELSE"));

            Assert.IsFalse(Create().TryDecrypt(other.Encrypt("x"), out _));
        }

        [Test]
        public void TryDecrypt_RejectsNullAndShortData()
        {
            var cipher = Create();

            Assert.IsFalse(cipher.TryDecrypt(null, out _));
            Assert.IsFalse(cipher.TryDecrypt(new byte[10], out _));
        }

        [Test]
        public void Constructor_RejectsAMagicThatIsNotFourBytes()
        {
            Assert.Throws<ArgumentException>(() => new SaveCipher(Secret, "Tests.", new byte[] { 1, 2, 3 }));
            Assert.Throws<ArgumentException>(() => new SaveCipher(Array.Empty<byte>(), "Tests.", Magic));
        }

        private SaveCipher Create() => new SaveCipher(Secret, "Tests.", Magic);
    }
}
