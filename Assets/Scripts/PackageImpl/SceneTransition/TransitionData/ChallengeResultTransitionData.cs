using ToriStudio.MemoryRogue.Features.Run.Challenge;

namespace ToriStudio.MemoryRogue.PackageImpl.SceneTransition
{
    /// <summary>
    /// チャレンジが終わった（リザルトへ）。結果は送る側（マップ、負けたときはマップが戦闘に渡した関数）が
    /// 記録を済ませて確定させたもので、この画面は見せるだけ。
    /// </summary>
    public sealed class ChallengeResultTransitionData : ResultSceneTransitionDataBase
    {
        public ChallengeResult Result { get; }

        public ChallengeResultTransitionData(ChallengeResult result)
        {
            Result = result;
        }
    }
}
