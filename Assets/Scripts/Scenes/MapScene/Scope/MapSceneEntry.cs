using System.Threading;
using Cysharp.Threading.Tasks;
using VContainer;
using ToriStudio.Framework2D.VContainer;
using ToriStudio.MemoryRogue.Common.PackageImpl.SceneTransition;
using ToriStudio.MemoryRogue.MapScene.Route;
using ToriStudio.MemoryRogue.MapScene.RunRule;
using ToriStudio.MemoryRogue.MapScene.Tutorial;
using ToriStudio.MemoryRogue.MapScene.Windows;

namespace ToriStudio.MemoryRogue.MapScene.Scope
{
    /// <summary>
    /// マップを始める順番を持つ。窓口どうしをつないだ（Connect）後、着いたときの反映（RunRule.Arrive）→ その後の値でウインドウ・経路・ボタン → チュートリアル、の順が仕様。
    /// 覆いの下で演出が進まないよう、移動・報酬・ファーストビルド・会話は OnRevealed で始め、会話の後に何をするかもここで決める。
    /// </summary>
    public sealed class MapSceneEntry : GameSceneEntryBase<MapSceneTransitionData>
    {
        private readonly MapModuleWiring _wiring;
        private readonly MapRunRuleFacade _run;
        private readonly MapWindowsFacade _windows;
        private readonly MapRouteFacade _route;
        private readonly MapTutorialFacade _tutorial;
        private readonly IObjectResolver _resolver;

        // デバッグ機能はリリースビルドに無いので、型を引数に書かずにコンテナから引く
        public MapSceneEntry(
            MapModuleWiring wiring,
            MapRunRuleFacade run,
            MapWindowsFacade windows,
            MapRouteFacade route,
            MapTutorialFacade tutorial,
            IObjectResolver resolver,
            SceneEntryContext context)
            : base(context)
        {
            _wiring = wiring;
            _run = run;
            _windows = windows;
            _route = route;
            _tutorial = tutorial;
            _resolver = resolver;
        }

        protected override async UniTask OnEnterAsync(CancellationToken token)
        {
            _wiring.Connect();
            _run.Arrive();

            await _windows.CreateWindowsAsync(token);
            _route.Initialize();
            _windows.Initialize();
            _tutorial.Initialize();
            if (_run.StartsMapWalkthrough)
            {
                _tutorial.PlayMapSequence();
            }

#if UNITY_EDITOR || DEVELOPMENT_BUILD
            _resolver.Resolve<MapDebugCommands>();
#endif
        }

        public override void OnRevealed()
        {
            _route.Begin();
            _windows.ShowFirstBuild(_run.FirstBuild);

            if (_run.PlaysOpeningThenTutorialQuestion)
            {
                _windows.PlayConversation(_run.OpeningConversation, _tutorial.AskOrSkip);
            }
            else if (_run.PlaysClearConversationThenEnding)
            {
                _windows.PlayConversation(_run.ClearConversation, _run.CompleteCampaign);
            }
            else if (_run.PlaysClearConversationThenReward)
            {
                _windows.PlayConversation(_run.ClearConversation, _route.ShowReward);
            }
        }
    }
}
