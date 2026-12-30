using ToriStudio.SoundPlayback;

namespace ToriStudio.MemoryRogue.Common.PackageImpl.SoundPlayback
{
    /// <summary>
    /// このゲームの効果音（SeId）で ISePlayer を鳴らす。値の名前（SoundLibrary の行の名前）にしてパッケージに渡す。None は何もしない。
    /// </summary>
    public static class SeIdExtensions
    {
        public static void PlaySe(this ISePlayer player, SeId id)
        {
            if (id == SeId.None) return;
            player.PlaySe(SoundPlayer.NameOf(id));
        }

        public static void StopSe(this ISePlayer player, SeId id)
        {
            if (id == SeId.None) return;
            player.StopSe(SoundPlayer.NameOf(id));
        }
    }
}
