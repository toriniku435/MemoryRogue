using UnityEngine;
using VContainer;
using VContainer.Unity;
using ToriStudio.Framework2D.VContainer;
using ToriStudio.LocalData;
using ToriStudio.Tutorials;
using ToriStudio.MemoryRogue.Common.Interaction;
using ToriStudio.MemoryRogue.Common.MasterData;
using ToriStudio.MemoryRogue.Common.PackageImpl.SoundPlayback;
#if UNITY_EDITOR || DEVELOPMENT_BUILD
using ToriStudio.DebugMenu;
#endif

namespace ToriStudio.MemoryRogue.Common.Boot
{
    /// <summary>
    /// ゲーム全体の DI の根のスコープ（GameBoot.prefab の根）。ゲームの窓口（〜Manager）を作って RegisterInstance で登録する（static な入口は持たない）。
    /// リポジトリは登録しない: いつ作られるかは LocalDataFacade の中の話なので、使う側はそこから引く。
    /// </summary>
    [RequireComponent(typeof(GameBoot))]
    public sealed class GameLifetimeScope : RootLifetimeScope<GameBootEntryPoint>
    {
        protected override void ConfigureApp(IContainerBuilder builder)
        {
            var boot = GetComponent<GameBoot>();
            builder.RegisterComponent(boot);
            builder.RegisterInstance(boot.PlayerData);

            builder.RegisterInstance(new MasterDataManager());
            builder.RegisterInstance(new LocalDataFacade());
            builder.RegisterInstance(new TutorialFacade());
            builder.RegisterInstance(new InputLock());
#if UNITY_EDITOR || DEVELOPMENT_BUILD
            builder.RegisterInstance(new DebugMenuFacade());
#endif

            // 効果音だけ使う側には ISePlayer（基底が登録）、BGM や音量も扱う側には SoundPlayer を渡す
            builder.Register<SoundPlayer>(Lifetime.Singleton);
        }
    }
}
