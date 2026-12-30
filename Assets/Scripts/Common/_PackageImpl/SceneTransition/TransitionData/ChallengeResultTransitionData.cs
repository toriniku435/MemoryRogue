using ToriStudio.MemoryRogue.Features.Run.Challenge;

namespace ToriStudio.MemoryRogue.Common.PackageImpl.SceneTransition
{
    /// <summary>
    /// チャレンジが終わった（リザルトへ）。どのチャレンジか、到達した階層、踏破したか、それを記録した後の最高到達階層。
    /// 記録は送る側（マップ、負けたときはマップが戦闘に渡した関数）が済ませてから作る。リザルトは見せるだけ。
    /// </summary>
    public sealed class ChallengeResultTransitionData : ResultSceneTransitionDataBase
    {
        public ChallengeType Challenge { get; }

        // 1始まり。踏破したなら最後の階層
        public int ReachedLayer { get; }

        public bool IsCleared { get; }

        // 今回を含めた
        public int BestLayer { get; }

        public bool IsNewRecord { get; }

        // previousBest: 今回の前の最高到達階層（まだ遊んでいなければ 0）
        public ChallengeResultTransitionData(
            ChallengeType challenge,
            int reachedLayer,
            bool isCleared,
            int previousBest)
        {
            Challenge = challenge;
            ReachedLayer = reachedLayer < 1 ? 1 : reachedLayer;
            IsCleared = isCleared;
            IsNewRecord = ReachedLayer > previousBest;
            BestLayer = IsNewRecord ? ReachedLayer : previousBest;
        }
    }
}
