using ToriStudio.SceneTransitions;

namespace Framework2DSample
{
    /// <summary>
    /// タイトルへの入り方。遊んで戻ってきたときは、その回の点を持ってくる（起動の直後は null）
    /// </summary>
    public sealed class TitleSceneData : SceneTransitionData
    {
        public int? LastScore { get; }

        public TitleSceneData(int? lastScore = null)
            : base(SceneNames.Title)
        {
            LastScore = lastScore;
        }
    }
}
