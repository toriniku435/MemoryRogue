using VContainer;
using VContainer.Unity;

namespace ToriStudio.Framework2D.VContainer
{
    /// <summary>
    /// アプリ全体の DI のスコープ（根）。型引数が起動（TBoot）で、組み上がると VContainer が始める。アプリ固有の登録は ConfigureApp
    /// </summary>
    public abstract class RootLifetimeScope<TBoot> : RootLifetimeScopeBase
        where TBoot : AppBootEntryPointBase
    {
        private protected sealed override void RegisterBoot(IContainerBuilder builder)
        {
            builder.RegisterEntryPoint<TBoot>();
        }
    }
}
