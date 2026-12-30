using ToriStudio.Framework2D.VContainer;
using ToriStudio.LocalData;
using ToriStudio.MemoryRogue.Common.PackageImpl.LocalData;
using ToriStudio.MemoryRogue.Common.PackageImpl.SceneTransition;
using ToriStudio.MemoryRogue.Features.Run;
using ToriStudio.MemoryRogue.Features.Run.Challenge;

namespace ToriStudio.MemoryRogue.TitleScene.UseCase
{
    /// <summary>
    /// タイトルから、ラン（ストーリー / チャレンジ1回分）を始める・再開する・捨てる。ユーザーデータの削除もここ。
    /// </summary>
    public sealed class TitleRunUseCase
    {
        private readonly LocalDataFacade _localData;
        private readonly ISceneNavigator _sceneNavigator;

        private RunStateRepository Runs => _localData.Runs();

        public TitleRunUseCase(LocalDataFacade localData, ISceneNavigator sceneNavigator)
        {
            _localData = localData;
            _sceneNavigator = sceneNavigator;
        }

        public bool TryLoadSuspended(RunMode mode, out RunState run)
        {
            return Runs.TryGet(mode, out run);
        }

        public void StartNewCampaign(int episodeIndex)
        {
            Runs.StartCampaign(episodeIndex);
            _sceneNavigator.LoadScene(new MapSceneTransitionData(tutorial: MapTutorialEntry.AskTutorial));
        }

        public void StartNewChallenge(ChallengeCatalog.Entry challenge)
        {
            Runs.StartChallenge(challenge.Type, challenge.LayerCount, new System.Random().Next());
            _sceneNavigator.LoadScene(new MapSceneTransitionData());
        }

        public void Resume(RunState run)
        {
            Runs.Resume(run.RunMode.Mode);
            _sceneNavigator.LoadScene(new MapSceneTransitionData());
        }

        public void Discard(RunState run)
        {
            Runs.Delete(run.RunMode.Mode);
        }

        public void DeleteUserData()
        {
            Runs.Delete(RunMode.Campaign);
            Runs.Delete(RunMode.Challenge);
            _localData.ClearRecords().Delete();
            _localData.Settings().SetHasSeenTutorial(false);
            _localData.SaveSettings();
        }
    }
}
