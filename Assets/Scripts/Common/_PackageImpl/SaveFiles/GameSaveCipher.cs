using ToriStudio.SaveFiles;

namespace ToriStudio.MemoryRogue.Common.PackageImpl.SaveFiles
{
    /// <summary>
    /// このゲームのセーブの鍵。鍵の元・鍵を作る文字列・MAGIC は、パッケージにする前の SaveCipher と同じ値のまま。
    /// どれか1つでも変えると、それまでのセーブはすべて読めなくなる（GameSaveCipherTests が古いファイルで確かめる）。
    /// </summary>
    public static class GameSaveCipher
    {
        // ゲームの名前空間（ToriStudio.MemoryRogue）とは揃えない。揃えるとそれまでのセーブが読めなくなる
        private const string KeyContext = "Live2DCardRogue.Save.";
        private static readonly byte[] Magic = { (byte)'L', (byte)'2', (byte)'C', (byte)'R' };

        public static SaveCipher Default { get; } = new SaveCipher(BuildSecret(), KeyContext, Magic);

        // 文字列のまま置くとバイナリから一目で見つかるので、ばらばらの値を組み合わせて作る
        private static byte[] BuildSecret()
        {
            var a = new byte[] { 0x3A, 0x91, 0x5C, 0xE2, 0x07, 0xB4, 0x6F, 0x18 };
            var b = new byte[] { 0xD9, 0x24, 0x8E, 0x71, 0xC3, 0x5A, 0x0B, 0xF6 };
            var c = new byte[] { 0x62, 0xAF, 0x13, 0x9D, 0x48, 0xE7, 0x35, 0xCC };
            var secret = new byte[a.Length * 2];
            for (int i = 0; i < a.Length; i++)
            {
                secret[i] = (byte)(a[i] ^ c[i]);
                secret[a.Length + i] = (byte)(b[i] ^ c[a.Length - 1 - i]);
            }
            return secret;
        }
    }
}
