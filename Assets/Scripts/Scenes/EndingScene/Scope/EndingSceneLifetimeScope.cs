using VContainer;
using ToriStudio.MemoryRogue.Common.PackageImpl.SceneTransition;
using ToriStudio.MemoryRogue.EndingScene.Presenters;
using ToriStudio.MemoryRogue.EndingScene.Views;

namespace ToriStudio.MemoryRogue.EndingScene.Scope
{
    /// <summary>
    /// エンディングのコンポジションルート。成績は受け取るだけで、読み終えたらそのままリザルトへ渡す（EndingPresenter）。
    /// </summary>
    public sealed class EndingSceneLifetimeScope : GameSceneLifetimeScope<EndingSceneTransitionData, EndingSceneEntry, EndingSceneViewHolder>
    {
        protected override void ConfigureScene(IContainerBuilder builder)
        {
            builder.Register<EndingPresenter>(Lifetime.Scoped);
        }
    }
}
