using NUnit.Framework;
using UnityEngine;
using ToriStudio.MemoryRogue.Features.Battle;
using ToriStudio.MemoryRogue.Features.Run.Campaign;
using ToriStudio.MemoryRogue.Features.Run.Challenge;
using ToriStudio.MemoryRogue.Foundation.Sound;
using ToriStudio.MemoryRogue.PackageImpl.SceneTransition;
using ToriStudio.MemoryRogue.PackageImpl.Tutorials;

namespace ToriStudio.MemoryRogue.Tests.EditMode
{
    /// <summary>
    /// 遷移のデータは行き先を自分で持つ: どの型も決まった1つのシーンへ行く（行き先が複数あるなら型を分ける）
    /// </summary>
    public sealed class SceneTransitionDataTests
    {
        [Test]
        public void SceneTransitionData_GoesToItsOwnScene()
        {
            var result = new CampaignResult(0, 0, 0, 0, 0, CampaignRank.E, EndingRoute.Normal);

            Assert.AreEqual(SceneName.Title, new TitleSceneTransitionData().Destination);
            Assert.AreEqual(SceneName.Map, new MapSceneTransitionData().Destination);
            Assert.AreEqual(SceneName.Battle, new BattleSceneTransitionData(null, null, null).Destination);
            Assert.AreEqual(SceneName.Ending, new EndingSceneTransitionData(result).Destination);
            Assert.AreEqual(SceneName.Result, new ResultSceneTransitionData(result).Destination);
            var challenge = new ChallengeResult(ChallengeType.Normal, 30, true, 30, true);
            Assert.AreEqual(SceneName.Result, new ChallengeResultTransitionData(challenge).Destination);
        }

        [Test]
        public void MapSceneTransitionData_CarriesTheBattleResultOnlyWhenGiven()
        {
            Assert.IsNull(new MapSceneTransitionData().BattleResult);

            var result = new BattleResult(true, tokenBonusPercent: 50, tokensSpent: 100);
            Assert.AreSame(result, new MapSceneTransitionData(result).BattleResult);
        }

        [Test]
        public void BattleSceneTransitionData_StaysWithoutAReturn()
        {
            Assert.IsNull(new BattleSceneTransitionData(null, null, null).CreateReturnData);
        }

        [Test]
        public void BattleSceneTransitionData_PlaysTheBattleThemeUnlessToldOtherwise()
        {
            Assert.AreEqual(BgmId.Battle, new BattleSceneTransitionData(null, null, null).Bgm);
            Assert.AreEqual(
                BgmId.BossBattle,
                new BattleSceneTransitionData(null, null, null, bgm: BgmId.BossBattle).Bgm);
        }

        // 曲はデータの型が決める（行き先と同じ）。戦闘だけは呼ぶ側が渡す
        [Test]
        public void SceneTransitionData_PlaysItsScenesTrack()
        {
            var result = new CampaignResult(0, 0, 0, 0, 0, CampaignRank.E, EndingRoute.Normal);

            Assert.AreEqual(BgmId.Title, new TitleSceneTransitionData().Bgm);
            Assert.AreEqual(BgmId.Map, new MapSceneTransitionData().Bgm);
            Assert.AreEqual(BgmId.Title, new EndingSceneTransitionData(result).Bgm);
            Assert.AreEqual(BgmId.Title, new ResultSceneTransitionData(result).Bgm);
            var challenge = new ChallengeResult(ChallengeType.Normal, 30, true, 30, true);
            Assert.AreEqual(BgmId.Title, new ChallengeResultTransitionData(challenge).Bgm);
        }

        // 手順そのものは運ばない（前のシーンと一緒に解放されうる）。ID で運び、戦闘が TutorialCatalog から引き直す
        [Test]
        public void BattleSceneTransitionData_CarriesTheTutorialById()
        {
            Assert.IsNull(new BattleSceneTransitionData(null, null, null).TutorialId);

            var sequence = ScriptableObject.CreateInstance<TutorialSequence>();
            sequence.name = "BattleTutorial";
            try
            {
                Assert.AreEqual(
                    "BattleTutorial",
                    new BattleSceneTransitionData(null, null, null, tutorial: sequence).TutorialId);
            }
            finally
            {
                Object.DestroyImmediate(sequence);
            }
        }
    }
}
