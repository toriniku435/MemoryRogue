using VContainer;
using ToriStudio.MemoryRogue.Common.PackageImpl.SceneTransition;

namespace ToriStudio.MemoryRogue.BattleScene.Scope
{
    /// <summary>
    /// 戦闘シーンのコンポジションルート。何をどの寿命で登録するかだけを持つ。
    /// 窓口と司令塔の作り方は BattleModuleFactory、つなぎ方・始める順番・戦闘の進め方は司令塔（IBattleFlow。ふつうは BattleFlow）に任せる。
    /// </summary>
    public sealed class BattleSceneLifetimeScope : GameSceneLifetimeScope<BattleSceneTransitionData, BattleSceneEntry, BattleSceneViewHolder>
    {
        // 片付けは作った順の逆（BattleSceneEntry が受け取る司令塔の材料、BattleFlowContext の引数の順に作られる）
        protected override void ConfigureScene(IContainerBuilder builder)
        {
            // 窓口と司令塔はどれも BattleModuleFactory がコンテナにあるものだけで作る。窓口どうしが共有するものもそこが持つ
            builder.Register(resolver => new BattleModuleFactory(ViewHolder, resolver), Lifetime.Scoped);
            builder.Register(resolver => resolver.Resolve<BattleModuleFactory>().CreateUnits(), Lifetime.Scoped);
            builder.Register(resolver => resolver.Resolve<BattleModuleFactory>().CreateMatch(), Lifetime.Scoped);
            builder.Register(resolver => resolver.Resolve<BattleModuleFactory>().CreatePiles(), Lifetime.Scoped);
            builder.Register(resolver => resolver.Resolve<BattleModuleFactory>().CreateMonitor(), Lifetime.Scoped);
            builder.Register(resolver => resolver.Resolve<BattleModuleFactory>().CreateWindows(), Lifetime.Scoped);
            builder.Register(resolver => resolver.Resolve<BattleModuleFactory>().CreateFlow(), Lifetime.Scoped);
            builder.Register(resolver => resolver.Resolve<BattleModuleFactory>().CreateTargeting(), Lifetime.Scoped);
            builder.Register(resolver => resolver.Resolve<BattleModuleFactory>().CreateLogRecorder(), Lifetime.Scoped);
#if UNITY_EDITOR || DEVELOPMENT_BUILD
            builder.Register<BattleDebugCommands>(Lifetime.Scoped);
#endif
        }
    }
}
