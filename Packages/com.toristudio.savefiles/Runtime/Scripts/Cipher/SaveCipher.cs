using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;

namespace ToriStudio.SaveFiles
{
    /// <summary>
    /// セーブデータを AES-256-CBC で暗号化し、HMAC-SHA256 で改ざんを検知する（形: magic 4 / 版 1 / IV 16 / 暗号文 / MAC 32）。
    /// secret・keyContext・magic のどれか1つでも変えると、それまでのファイルはすべて読めなくなる。
    /// </summary>
    public sealed class SaveCipher
    {
        public const int MagicSize = 4;
        private const byte FormatVersion = 1;
        private const int IvSize = 16;
        private const int MacSize = 32;
        private const int HeaderSize = MagicSize + 1 + IvSize;

        private readonly byte[] _magic;
        private readonly byte[] _encryptionKey;
        private readonly byte[] _macKey;

        // secret: 鍵の元。ここから暗号化用と改ざん検知用の2つの鍵を作る
        // keyContext: 鍵を作るときに secret の後ろに付ける文字列（"encrypt" / "mac" の前に付く）
        // magic: ファイルの先頭に置く 4バイト。違う MAGIC のファイルは読まない
        public SaveCipher(byte[] secret, string keyContext, byte[] magic)
        {
            if (secret == null || secret.Length == 0) throw new ArgumentException("secret が空です", nameof(secret));
            if (magic == null || magic.Length != MagicSize) throw new ArgumentException(
                $"magic は {MagicSize} バイトです",
                nameof(magic));
            _magic = (byte[])magic.Clone();
            keyContext ??= string.Empty;
            _encryptionKey = Derive(secret, keyContext + "encrypt");
            _macKey = Derive(secret, keyContext + "mac");
        }

        public byte[] Encrypt(string plaintext)
        {
            using var aes = Aes.Create();
            aes.KeySize = 256;
            aes.Key = _encryptionKey;
            aes.Mode = CipherMode.CBC;
            aes.Padding = PaddingMode.PKCS7;
            aes.GenerateIV();

            byte[] cipherText;
            using (var encryptor = aes.CreateEncryptor())
            {
                var plainBytes = Encoding.UTF8.GetBytes(plaintext ?? string.Empty);
                cipherText = encryptor.TransformFinalBlock(plainBytes, 0, plainBytes.Length);
            }

            using var stream = new MemoryStream();
            stream.Write(_magic, 0, MagicSize);
            stream.WriteByte(FormatVersion);
            stream.Write(aes.IV, 0, IvSize);
            stream.Write(cipherText, 0, cipherText.Length);
            var body = stream.ToArray();

            var mac = ComputeMac(body, body.Length);
            var result = new byte[body.Length + MacSize];
            Buffer.BlockCopy(body, 0, result, 0, body.Length);
            Buffer.BlockCopy(mac, 0, result, body.Length, MacSize);
            return result;
        }

        // 改ざん・破損していなければ復号する。形が違う・署名が合わない・復号できないときは false
        public bool TryDecrypt(byte[] data, out string plaintext)
        {
            plaintext = null;
            if (data == null || data.Length < HeaderSize + MacSize + 16) return false;
            for (int i = 0; i < MagicSize; i++)
            {
                if (data[i] != _magic[i]) return false;
            }
            if (data[MagicSize] != FormatVersion) return false;

            // 先に署名を確かめる（書き換えられたものは復号しない）
            int bodyLength = data.Length - MacSize;
            var expected = ComputeMac(data, bodyLength);
            if (!FixedTimeEquals(expected, data, bodyLength)) return false;

            try
            {
                using var aes = Aes.Create();
                aes.KeySize = 256;
                aes.Key = _encryptionKey;
                aes.Mode = CipherMode.CBC;
                aes.Padding = PaddingMode.PKCS7;
                var iv = new byte[IvSize];
                Buffer.BlockCopy(data, MagicSize + 1, iv, 0, IvSize);
                aes.IV = iv;
                using var decryptor = aes.CreateDecryptor();
                var plainBytes = decryptor.TransformFinalBlock(data, HeaderSize, bodyLength - HeaderSize);
                plaintext = Encoding.UTF8.GetString(plainBytes);
                return true;
            }
            catch (CryptographicException)
            {
                return false;
            }
        }

        private byte[] ComputeMac(byte[] data, int length)
        {
            using var hmac = new HMACSHA256(_macKey);
            return hmac.ComputeHash(data, 0, length);
        }

        // 比べる時間から一致した長さを推測されないよう、途中で打ち切らずに最後まで比べる
        private bool FixedTimeEquals(byte[] expected, byte[] data, int offset)
        {
            int diff = 0;
            for (int i = 0; i < MacSize; i++)
            {
                diff |= expected[i] ^ data[offset + i];
            }
            return diff == 0;
        }

        private byte[] Derive(byte[] secret, string purpose)
        {
            using var sha = SHA256.Create();
            var purposeBytes = Encoding.UTF8.GetBytes(purpose);
            var input = new byte[secret.Length + purposeBytes.Length];
            Buffer.BlockCopy(secret, 0, input, 0, secret.Length);
            Buffer.BlockCopy(purposeBytes, 0, input, secret.Length, purposeBytes.Length);
            return sha.ComputeHash(input);
        }
    }
}
