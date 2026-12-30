using ToriStudio.MemoryRogue.Features.Run.Challenge;

namespace ToriStudio.MemoryRogue.Features.Run.Records
{
    /// <summary>
    /// チャレンジ1つぶんの最高記録。更新の決まりは ClearRecords が持つ。
    /// </summary>
    public sealed class ChallengeBest
    {
        public ChallengeType Challenge { get; }

        // 1始まり
        public int BestLayer { get; }

        // 終わりの無いエンドレスは常に false
        public bool IsCleared { get; }

        public ChallengeBest(ChallengeType challenge, int bestLayer, bool isCleared)
        {
            Challenge = challenge;
            BestLayer = bestLayer;
            IsCleared = isCleared;
        }
    }
}
