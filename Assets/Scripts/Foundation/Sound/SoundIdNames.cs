using System;

namespace ToriStudio.MemoryRogue.Foundation.Sound
{
    /// <summary>
    /// 音の ID をパッケージへ渡す名前（値の名前 = SoundLibrary の行の名前）にする。
    /// 鳴らすたびに ToString で文字列を作らないよう、先に並べておく（SeId / BgmId は 0 からの連番）。
    /// </summary>
    internal static class SoundIdNames
    {
        private static readonly string[] SeNames = BuildNames<SeId>();
        private static readonly string[] BgmNames = BuildNames<BgmId>();

        public static string NameOf(SeId id) => Lookup(SeNames, (int)id, id);

        public static string NameOf(BgmId id) => Lookup(BgmNames, (int)id, id);

        private static string Lookup<TId>(string[] names, int index, TId id) where TId : struct, Enum
        {
            return index >= 0 && index < names.Length && names[index] != null ? names[index] : id.ToString();
        }

        private static string[] BuildNames<TId>() where TId : struct, Enum
        {
            var values = (TId[])Enum.GetValues(typeof(TId));
            int max = 0;
            foreach (var value in values)
            {
                max = Math.Max(max, Convert.ToInt32(value));
            }
            var names = new string[max + 1];
            foreach (var value in values)
            {
                names[Convert.ToInt32(value)] = value.ToString();
            }
            return names;
        }
    }
}
