using System;

namespace ToriStudio.MemoryRogue.Features.Run.Campaign
{
    /// <summary>
    /// エピソードの解放の決まり: 最初はいつでも、それより後は1つ前をクリアしたら選べる。
    /// クリアしたかどうかは記録を持つ側に聞く。
    /// </summary>
    public static class EpisodeUnlockRule
    {
        // 条件が無ければ -1
        public static int GetRequiredEpisode(int episodeIndex) => episodeIndex > 0 ? episodeIndex - 1 : -1;

        public static bool IsUnlocked(int episodeIndex, Func<int, bool> hasCleared)
        {
            int required = GetRequiredEpisode(episodeIndex);
            return required < 0 || hasCleared.Invoke(required);
        }
    }
}
