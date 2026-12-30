using VContainer;
using ToriStudio.Framework2D.VContainer;
using ToriStudio.LocalData;
using ToriStudio.Tutorials;
using ToriStudio.MemoryRogue.Common.AssetLoading;
using ToriStudio.MemoryRogue.Common.PackageImpl.SceneTransition;
using ToriStudio.MemoryRogue.Features.Run;
using ToriStudio.MemoryRogue.Features.Run.Challenge;
using ToriStudio.MemoryRogue.Features.Units;
using ToriStudio.MemoryRogue.MapScene.Route;
using ToriStudio.MemoryRogue.MapScene.RunRule;
using ToriStudio.MemoryRogue.MapScene.Tutorial;
using ToriStudio.MemoryRogue.MapScene.Windows;

namespace ToriStudio.MemoryRogue.MapScene.Scope
{
    /// <summary>
    /// モジュールの窓口どうしのつなぎを1か所に持つ。Create… はコンテナにあるものだけで窓口を作り、ほかの窓口は引かない。
    /// ほかのモジュールとのやりとり（頼む・聞く・知らせる）はすべて Connect で、窓口がそろってから各窓口の Connect に渡す。だから窓口を作る順には頼らない。
    /// </summary>
    public sealed class MapModuleWiring
    {
        private readonly MapSceneViewHolder _views;
        private readonly IObjectResolver _resolver;

        public MapModuleWiring(MapSceneViewHolder views, IObjectResolver resolver)
        {
            _views = views;
            _resolver = resolver;
        }

        public MapRunRuleFacade CreateRunRule()
        {
            return new MapRunRuleFacade(new MapRunRuleContext(
                _resolver.Resolve<LocalDataFacade>(),
                _resolver.Resolve<ISceneNavigator>(),
                _resolver.Resolve<RunBalance>(),
                _resolver.Resolve<EndlessBalance>(),
                _resolver.Resolve<MapSceneTransitionData>()));
        }

        public MapWindowsFacade CreateWindows()
        {
            return new MapWindowsFacade(new MapWindowsContext(
                _resolver.Resolve<IWindowHost>(),
                _views.WindowViews,
                _views.RouteViews.TokenCounter,
                _resolver.Resolve<LocalDataFacade>(),
                _resolver.Resolve<RunBalance>(),
                _resolver.Resolve<AssetLoader>()));
        }

        public MapRouteFacade CreateRoute()
        {
            return new MapRouteFacade(new MapRouteContext(
                _views.RouteViews,
                _resolver.Resolve<PlayerData>().Portrait,
                _resolver.Resolve<LocalDataFacade>()));
        }

        public MapTutorialFacade CreateTutorial()
        {
            return new MapTutorialFacade(new MapTutorialContext(
                _resolver.Resolve<LocalDataFacade>(),
                _resolver.Resolve<ISceneNavigator>(),
                _resolver.Resolve<CampaignTutorialData>(),
                _resolver.Resolve<MapSceneTransitionData>(),
                _views.TutorialViews,
                _resolver.Resolve<TutorialFacade>()));
        }

        // マップが動き出す前（着いたときの反映より前）に呼ぶ。どの窓口の Connect も作るだけで相手を呼ばないので、呼ぶ順は問わない
        public void Connect()
        {
            var run = _resolver.Resolve<MapRunRuleFacade>();
            var windows = _resolver.Resolve<MapWindowsFacade>();
            var route = _resolver.Resolve<MapRouteFacade>();
            var tutorial = _resolver.Resolve<MapTutorialFacade>();

            ConnectRunRule(run, tutorial);
            ConnectWindows(windows, run);
            ConnectRoute(route, run, windows);
            ConnectTutorial(tutorial, run, windows, route);
        }

        private void ConnectRunRule(MapRunRuleFacade run, MapTutorialFacade tutorial)
        {
            run.Connect(new MapRunRuleConnections(() => tutorial.IsInMapWalkthrough));
        }

        // ランの状態の書き戻しと中断は RunRule が持つ
        private void ConnectWindows(MapWindowsFacade windows, MapRunRuleFacade run)
        {
            windows.Connect(new MapWindowsConnections(
                () => run.CurrentStage,
                run.ApplyUnitUpgrade,
                run.ApplyDeckSaved,
                run.ApplyShopPurchase,
                run.Suspend));
        }

        private void ConnectRoute(MapRouteFacade route, MapRunRuleFacade run, MapWindowsFacade windows)
        {
            var runRuleAccess = new MapRouteRunRuleAccess(
                run.StageCount,
                run.LayerText,
                run.IsCompleted,
                () => run.ArrivedFromIndex,
                () => run.Reward,
                () => run.PlaysClearConversationThenReward,
                run.StartStage);
            route.Connect(new MapRouteConnections(runRuleAccess, windows.ShowConfirm, windows.ShowReward));
        }

        private void ConnectTutorial(
            MapTutorialFacade tutorial,
            MapRunRuleFacade run,
            MapWindowsFacade windows,
            MapRouteFacade route)
        {
            tutorial.Connect(new MapTutorialConnections(
                run.HasStory,
                MapRunRuleFacade.ReturnFromPracticeBattle,
                windows.ShowConfirm,
                () => windows.IsConfirmOpen,
                () => route.CurrentCellTransform,
                // チュートリアルを飛ばしたら、見ずに始めたときと同じくファーストビルドから
                () => windows.ShowFirstBuild(run.StartFirstBuild())));
        }
    }
}
