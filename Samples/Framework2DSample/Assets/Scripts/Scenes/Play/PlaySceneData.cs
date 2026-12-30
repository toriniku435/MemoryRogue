using ToriStudio.SceneTransitions;

namespace Framework2DSample
{
    /// <summary>
    /// 遊ぶ画面への入り方。1回の長さは呼ぶ側が決める
    /// </summary>
    public sealed class PlaySceneData : SceneTransitionData
    {
        public float RoundSeconds { get; }

        public PlaySceneData(float roundSeconds)
            : base(SceneNames.Play)
        {
            RoundSeconds = roundSeconds;
        }
    }
}
