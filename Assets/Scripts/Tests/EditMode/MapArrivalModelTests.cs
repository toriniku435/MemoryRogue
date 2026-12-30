using System;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;
using ToriStudio.MemoryRogue.Common.Conversation;
using ToriStudio.MemoryRogue.Common.PackageImpl.SceneTransition;
using ToriStudio.MemoryRogue.Features.Battle;
using ToriStudio.MemoryRogue.Features.Cards;
using ToriStudio.MemoryRogue.Features.Run;
using ToriStudio.MemoryRogue.Features.Units;
using ToriStudio.MemoryRogue.MapScene.RunRule;

namespace ToriStudio.MemoryRogue.Tests.EditMode
{
    /// <summary>
    /// マップへの訪問の始め方: 練習の戦闘の結果は使わない、チュートリアルの間はファーストビルドを待つ、勝ってきたステージの会話を報酬より先に流す
    /// </summary>
    public sealed class MapArrivalModelTests
    {
        private ConversationData _conversation;

        [TearDown]
        public void TearDown()
        {
            if (_conversation != null)
            {
                UnityEngine.Object.DestroyImmediate(_conversation);
            }
        }

        [Test]
        public void AfterThePracticeBattle_IgnoresTheResult()
        {
            var model = Create(new MapSceneTransitionData(
                new BattleResult(false),
                MapTutorialEntry.AfterPracticeBattle));

            Assert.AreEqual(MapTutorialEntry.AfterPracticeBattle, model.TutorialEntry);
            Assert.IsNull(model.BattleResult);
            Assert.IsTrue(model.CanOpenFirstBuild);
        }

        [Test]
        public void OnANewCampaign_AsksAboutTheTutorialBeforeTheFirstBuild()
        {
            var model = Create(new MapSceneTransitionData(tutorial: MapTutorialEntry.AskTutorial));

            Assert.AreEqual(MapTutorialEntry.AskTutorial, model.TutorialEntry);
            Assert.AreEqual(MapRevealFlowState.OpeningThenTutorialQuestion, model.RevealFlowState);
            Assert.IsFalse(model.CanOpenFirstBuild);
        }

        [Test]
        public void DuringTheMapTutorial_OpensNoFirstBuild()
        {
            var model = Create(new MapSceneTransitionData(tutorial: MapTutorialEntry.MapWalkthrough));

            Assert.AreEqual(MapTutorialEntry.MapWalkthrough, model.TutorialEntry);
            Assert.IsFalse(model.CanOpenFirstBuild);
        }

        [Test]
        public void FromAnOrdinaryBattle_KeepsTheResult()
        {
            var result = new BattleResult(true);
            var model = Create(new MapSceneTransitionData(result));

            Assert.AreEqual(MapTutorialEntry.None, model.TutorialEntry);
            Assert.AreSame(result, model.BattleResult);
            Assert.IsTrue(model.CanOpenFirstBuild);
        }

        [Test]
        public void SetResult_AWinWithAConversation_PlaysItBeforeTheReward()
        {
            var model = Create(new MapSceneTransitionData());            var reward = new StageReward(true, 100, null);
            var stage = new StagePlan(new EnemyData[0], EnemyStrength.None, reward, reward, CreateConversation());

            model.SetResult(new CardData[0], new StageOutcome(0, reward, stage, completedNow: false));

            Assert.AreEqual(MapRevealFlowState.ClearConversationThenReward, model.RevealFlowState);
            Assert.IsTrue(model.NeedsSave);
        }

        [Test]
        public void SetResult_TheLastStage_GoesToTheEndingAfterTheConversation()
        {
            var model = Create(new MapSceneTransitionData());            var stage = new StagePlan(new EnemyData[0], EnemyStrength.None, null, null, CreateConversation());

            model.SetResult(new CardData[0], new StageOutcome(null, null, stage, completedNow: true));

            Assert.AreEqual(MapRevealFlowState.ClearConversationThenEnding, model.RevealFlowState);
            Assert.IsFalse(model.NeedsSave);
        }

        [Test]
        public void NothingApplied_NeedsNoSaveAndPlaysNothing()
        {
            var model = Create(new MapSceneTransitionData());
            Assert.IsFalse(model.NeedsSave);
            Assert.AreEqual(MapRevealFlowState.None, model.RevealFlowState);
            Assert.IsNull(model.ClearConversation);
        }

        private MapArrivalModel Create(MapSceneTransitionData data)
        {
            return new MapArrivalModel(data);
        }

        private ConversationData CreateConversation()
        {
            _conversation = ScriptableObject.CreateInstance<ConversationData>();
            var field = typeof(ConversationData).GetField("_lines", BindingFlags.NonPublic | BindingFlags.Instance);
            var lines = Array.CreateInstance(field.FieldType.GetElementType(), 1);
            lines.SetValue(Activator.CreateInstance(field.FieldType.GetElementType()), 0);
            field.SetValue(_conversation, lines);
            return _conversation;
        }
    }
}
