using NUnit.Framework;
using ToriStudio.MemoryRogue.Common.PackageImpl.SceneTransition;
using ToriStudio.MemoryRogue.MapScene.Tutorial;

namespace ToriStudio.MemoryRogue.Tests.EditMode
{
    /// <summary>
    /// マップにいる間のチュートリアルの状態は、マップへの入り方で始まる: 新しいストーリーは聞き、見ると答えたらその場で説明。練習の戦闘から戻ったら、もう関係ない
    /// </summary>
    public sealed class MapTutorialModelTests
    {
        [TestCase(MapTutorialEntry.None, MapTutorialState.None)]
        [TestCase(MapTutorialEntry.AskTutorial, MapTutorialState.Asking)]
        [TestCase(MapTutorialEntry.MapWalkthrough, MapTutorialState.MapWalkthrough)]
        [TestCase(MapTutorialEntry.AfterPracticeBattle, MapTutorialState.None)]
        public void StartsFromHowTheMapWasEntered(MapTutorialEntry entry, MapTutorialState expected)
        {
            using (var tutorial = new MapTutorialModel(new MapSceneTransitionData(tutorial: entry)))
            {
                Assert.AreEqual(expected, tutorial.State.CurrentValue);
            }
        }

        [Test]
        public void Decline_LeavesTheTutorial()
        {
            using (var tutorial = new MapTutorialModel(new MapSceneTransitionData(tutorial: MapTutorialEntry.AskTutorial)))
            {
                tutorial.Decline();

                Assert.IsFalse(tutorial.IsAsking);
                Assert.IsFalse(tutorial.IsInMapWalkthrough);
            }
        }

        [Test]
        public void StartMapWalkthrough_AfterAsking_StartsTheWalkthrough()
        {
            using (var tutorial = new MapTutorialModel(new MapSceneTransitionData(tutorial: MapTutorialEntry.AskTutorial)))
            {
                tutorial.StartMapWalkthrough();

                Assert.IsTrue(tutorial.IsInMapWalkthrough);
                Assert.IsFalse(tutorial.IsAsking);
            }
        }
    }
}
