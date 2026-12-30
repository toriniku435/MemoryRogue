using UnityEngine;
using VContainer;
using VContainer.Unity;
using ToriStudio.Framework2D.VContainer;
using ToriStudio.LocalData;

namespace Framework2DSample
{
    /// <summary>
    /// 根のスコープ。画面・遷移・ウインドウ・音は基底が登録するので、書くのはこのゲームの分だけ
    /// </summary>
    [RequireComponent(typeof(AppBoot))]
    public sealed class AppLifetimeScope : RootLifetimeScope<AppBootEntryPoint>
    {
        protected override void ConfigureApp(IContainerBuilder builder)
        {
            builder.RegisterComponent(GetComponent<AppBoot>());
            builder.RegisterInstance(new LocalDataFacade());
        }
    }
}
