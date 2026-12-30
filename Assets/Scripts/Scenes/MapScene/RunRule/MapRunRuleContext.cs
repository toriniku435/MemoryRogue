using ToriStudio.Framework2D.VContainer;
using ToriStudio.LocalData;
using ToriStudio.MemoryRogue.Common.PackageImpl.SceneTransition;
using ToriStudio.MemoryRogue.Features.Run;
using ToriStudio.MemoryRogue.Features.Run.Challenge;

namespace ToriStudio.MemoryRogue.MapScene.RunRule
{
    /// <summary>
    /// マップでのラン（RunRule）の窓口を作るのに要る、ほかのモジュールに頼らないもの。MapRunRuleFacade のコンストラクタに渡す。
    /// ほかのモジュールに聞くこと（チュートリアル中か）は MapRunRuleConnections で、Connect のときに受け取る。
    /// </summary>
    public sealed class MapRunRuleContext
    {
        public LocalDataFacade LocalData { get; }
        public ISceneNavigator SceneNavigator { get; }
        public RunBalance Balance { get; }
        public EndlessBalance EndlessBalance { get; }
        public MapSceneTransitionData Data { get; }

        public MapRunRuleContext(
            LocalDataFacade localData,
            ISceneNavigator sceneNavigator,
            RunBalance balance,
            EndlessBalance endlessBalance,
            MapSceneTransitionData data)
        {
            LocalData = localData;
            SceneNavigator = sceneNavigator;
            Balance = balance;
            EndlessBalance = endlessBalance;
            Data = data;
        }
    }
}
