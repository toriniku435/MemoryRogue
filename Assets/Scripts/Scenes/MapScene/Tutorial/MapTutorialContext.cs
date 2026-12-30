using ToriStudio.Framework2D.VContainer;
using ToriStudio.LocalData;
using ToriStudio.Tutorials;
using ToriStudio.MemoryRogue.Common.PackageImpl.SceneTransition;

namespace ToriStudio.MemoryRogue.MapScene.Tutorial
{
    /// <summary>
    /// マップのチュートリアル（Tutorial）の窓口を作るのに要る、ほかのモジュールに頼らないもの。MapTutorialFacade のコンストラクタに渡す。
    /// 確認ウインドウ・今いる部屋・練習の戦闘からの戻り方は MapTutorialConnections で、Connect のときに受け取る。
    /// </summary>
    public sealed class MapTutorialContext
    {
        public LocalDataFacade LocalData { get; }
        public ISceneNavigator SceneNavigator { get; }
        public CampaignTutorialData Tutorial { get; }
        // チュートリアルの始まり方（MapSceneTransitionData.Tutorial）
        public MapSceneTransitionData Data { get; }
        public MapTutorialViews Views { get; }
        public TutorialFacade TutorialFacade { get; }

        public MapTutorialContext(
            LocalDataFacade localData,
            ISceneNavigator sceneNavigator,
            CampaignTutorialData tutorial,
            MapSceneTransitionData data,
            MapTutorialViews views,
            TutorialFacade tutorialFacade)
        {
            LocalData = localData;
            SceneNavigator = sceneNavigator;
            Tutorial = tutorial;
            Data = data;
            Views = views;
            TutorialFacade = tutorialFacade;
        }
    }
}
