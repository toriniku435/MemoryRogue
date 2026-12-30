using ToriStudio.SceneTransitions;

namespace ToriStudio.Framework2D.VContainer.Tests.EditMode
{
    /// <summary>
    /// テストで入るシーンのデータ。読み込みはしないので遷移先の名前は何でもよい
    /// </summary>
    internal sealed class TestSceneData : SceneTransitionData
    {
        public TestSceneData() : base("TestScene")
        {
        }
    }

    /// <summary>
    /// 別のシーンのデータ。SceneEnterSequence&lt;TestSceneData&gt; が受け取らないことを確かめるのに使う
    /// </summary>
    internal sealed class OtherSceneData : SceneTransitionData
    {
        public OtherSceneData() : base("OtherScene")
        {
        }
    }
}
