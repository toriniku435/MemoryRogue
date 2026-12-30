using VContainer;
using VContainer.Unity;
using ToriStudio.SceneTransitions;
using ToriStudio.SoundPlayback;
using ToriStudio.WindowHosting;

namespace ToriStudio.Framework2D.VContainer
{
    /// <summary>
    /// アプリ全体の DI のスコープ（根）の、起動の型を知らない部分。これを根に付けたプレハブを BootSettings に設定すると、起動のシーンで1つ出る。Awake で組み立てて DontDestroyOnLoad に残る。シーンのスコープ（SceneLifetimeScopeBase）はこれを親にする。
    /// 窓口（〜Manager）はここで作って RegisterInstance する: VContainer は RegisterInstance したものを Dispose しないので、終わるときに窓口は片付かない（後に残ったシーンがまだ使うため）。
    /// シーンのコードには窓口ではなく ISceneNavigator / IWindowHost / ISePlayer を渡す
    /// </summary>
    public abstract class RootLifetimeScopeBase : LifetimeScope
    {
        // 起動のシーンを離れても残す。組み立てより先に（base.Awake より前に）行う
        protected override void Awake()
        {
            DontDestroyOnLoad(gameObject);
            base.Awake();
        }

        protected sealed override void Configure(IContainerBuilder builder)
        {
            builder.RegisterInstance(new SoundPlaybackFacade()).AsSelf().As<ISePlayer>();
            builder.RegisterInstance(new SceneTransitionFacade());
            builder.RegisterInstance(new WindowHostingFacade());
            builder.Register<SceneNavigator>(Lifetime.Singleton).As<ISceneNavigator>();
            builder.Register<WindowHost>(Lifetime.Singleton).As<IWindowHost>();
            RegisterBoot(builder);
            ConfigureApp(builder);
        }

        private protected abstract void RegisterBoot(IContainerBuilder builder);

        protected abstract void ConfigureApp(IContainerBuilder builder);
    }
}
