using UnityEngine;
using VContainer;
using ToriStudio.MemoryRogue.Common.PackageImpl.SceneTransition;
using ToriStudio.MemoryRogue.Features.Run;
using ToriStudio.MemoryRogue.Features.Run.Challenge;
using ToriStudio.MemoryRogue.MapScene.Tutorial;

namespace ToriStudio.MemoryRogue.MapScene.Scope
{
    /// <summary>
    /// マップシーンのコンポジションルート。何をどの寿命で登録するかと、Inspector で渡すデータアセットだけを持つ。
    /// 窓口どうしのつなぎは MapModuleWiring、始める順番は MapSceneEntry、ストーリーとチャレンジの違いは RunRule に任せる。
    /// </summary>
    public sealed class MapSceneLifetimeScope : GameSceneLifetimeScope<MapSceneTransitionData, MapSceneEntry, MapSceneViewHolder>
    {
        [Header("Data")]
        [SerializeField] private RunBalance _balance;
        [SerializeField] private EndlessBalance _endlessBalance;
        [SerializeField] private CampaignTutorialData _tutorial;

        // 片付けは作った順の逆（MapSceneEntry が受け取る順に作られる）
        protected override void ConfigureScene(IContainerBuilder builder)
        {
            builder.RegisterInstance(_balance);
            builder.RegisterInstance(_endlessBalance);
            builder.RegisterInstance(_tutorial);

            // 窓口はどれも、配線（MapModuleWiring）がコンテナにあるものだけで作る
            builder.Register(resolver => new MapModuleWiring(ViewHolder, resolver), Lifetime.Scoped);
            builder.Register(resolver => resolver.Resolve<MapModuleWiring>().CreateRunRule(), Lifetime.Scoped);
            builder.Register(resolver => resolver.Resolve<MapModuleWiring>().CreateWindows(), Lifetime.Scoped);
            builder.Register(resolver => resolver.Resolve<MapModuleWiring>().CreateRoute(), Lifetime.Scoped);
            builder.Register(resolver => resolver.Resolve<MapModuleWiring>().CreateTutorial(), Lifetime.Scoped);
#if UNITY_EDITOR || DEVELOPMENT_BUILD
            builder.Register<MapDebugCommands>(Lifetime.Scoped);
#endif
        }
    }
}
