using VContainer;
using ToriStudio.Framework2D.VContainer;

namespace Framework2DSample
{
    /// <summary>
    /// 遊ぶ画面のスコープ。破棄はコンテナの仕事で、シーンを抜けるときに作った逆の順で行われる
    /// </summary>
    public sealed class PlayLifetimeScope : SceneLifetimeScope<PlaySceneData, PlayEntry, PlayViewHolder>
    {
        protected override void ConfigureScene(IContainerBuilder builder)
        {
            builder.Register<PlayWindowService>(Lifetime.Scoped);
            builder.Register<PlayPresenter>(Lifetime.Scoped);
        }
    }
}
