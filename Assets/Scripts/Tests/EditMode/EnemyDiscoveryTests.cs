using System.Collections.Generic;
using System.IO;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;
using ToriStudio.MemoryRogue.Common.PackageImpl.LocalData;
using ToriStudio.MemoryRogue.Features.Run;
using ToriStudio.MemoryRogue.Features.Run.Campaign;
using ToriStudio.MemoryRogue.Features.Run.Challenge;
using ToriStudio.MemoryRogue.Features.Units;
using ToriStudio.MemoryRogue.TitleScene.Helpers;

namespace ToriStudio.MemoryRogue.Tests.EditMode
{
    /// <summary>
    /// エネミーコレクションの「出会ったことがある敵」: 戦った敵の記録と、記録を始める前のデータからの割り出し
    /// </summary>
    public sealed class EnemyDiscoveryTests
    {
        private string _directory;

        [SetUp]
        public void SetUp()
        {
            _directory = Path.Combine(
                Path.GetTempPath(),
                "MemoryRogueEnemyTests_" + System.Guid.NewGuid().ToString("N"));
        }

        [TearDown]
        public void TearDown()
        {
            if (Directory.Exists(_directory))
            {
                Directory.Delete(_directory, true);
            }
        }

        // 戦った敵は記録に残り、同じ敵は一度だけ
        [Test]
        public void RecordDiscoveredEnemies_AddsEachEnemyOnce()
        {
            var records = new ClearRecordRepository(TestSaveStores.Cipher(_directory));
            var trojan = NewEnemy("Trojan");

            records.RecordDiscoveredEnemies(new[] { trojan, trojan });
            records.RecordDiscoveredEnemies(new[] { NewEnemy("Botnet") });

            var reloaded = new ClearRecordRepository(TestSaveStores.Cipher(_directory));
            reloaded.Load();
            CollectionAssert.AreEqual(new[] { "Trojan", "Botnet" }, reloaded.Data.discoveredEnemies);
        }

        // 記録だけ
        [Test]
        public void Resolve_UsesTheRecord()
        {
            var clear = new CampaignClearData { discoveredEnemies = new List<string> { "X" } };

            var ids = EnemyDiscoveryHelper.Resolve(clear, null, null, NewBalance(), null);

            CollectionAssert.AreEquivalent(new[] { "X" }, ids);
        }

        // クリアしたエピソードは全ステージの敵に出会っている
        [Test]
        public void Resolve_AClearedEpisodeCountsEveryStage()
        {
            var clear = new CampaignClearData();
            clear.clears.Add(new CampaignClearRecord { episodeIndex = 0 });

            var ids = EnemyDiscoveryHelper.Resolve(clear, null, null, NewBalance(), null);

            CollectionAssert.AreEquivalent(new[] { "A", "B", "C" }, ids);
        }

        // 中断しているストーリーは、今いるステージより前の敵だけ（今のステージはまだ戦っていないかもしれない）
        [Test]
        public void Resolve_ASuspendedCampaignCountsClearedStagesOnly()
        {
            var campaign = new RunState();
            campaign.Progress.Restore(2, 0, 0);

            var ids = EnemyDiscoveryHelper.Resolve(null, campaign, null, NewBalance(), null);

            CollectionAssert.AreEquivalent(new[] { "A", "B" }, ids);
        }

        // 中断しているエンドレスは、突破した階層の敵をシードから組み直す
        [Test]
        public void Resolve_ASuspendedEndlessRunCountsClearedLayers()
        {
            var a = NewEnemy("A");
            var entry = new EndlessBalance.EnemyEntry();
            SetPrivateField(entry, "_enemy", a);
            SetPrivateField(entry, "_fromLayer", 1);
            SetPrivateField(entry, "_canAppearAlone", true);
            var endlessBalance = ScriptableObject.CreateInstance<EndlessBalance>();
            SetPrivateField(endlessBalance, "_enemies", new[] { entry });

            Assert.IsEmpty(EnemyDiscoveryHelper.Resolve(
                null,
                null,
                NewChallengeRun(0, 0),
                NewBalance(),
                endlessBalance));
            CollectionAssert.AreEquivalent(new[] { "A" },
                EnemyDiscoveryHelper.Resolve(null, null, NewChallengeRun(3, 5), NewBalance(), endlessBalance));
        }

        private void SetPrivateField(object target, string fieldName, object value)
        {
            var field = target.GetType().GetField(fieldName, BindingFlags.Instance | BindingFlags.NonPublic);
            field.SetValue(target, value);
        }

        private EnemyData NewEnemy(string id)
        {
            var enemy = ScriptableObject.CreateInstance<EnemyData>();
            SetPrivateField(enemy, "_id", id);
            return enemy;
        }

        private StageData NewStage(params EnemyData[] enemies)
        {
            var stage = ScriptableObject.CreateInstance<StageData>();
            SetPrivateField(stage, "_enemies", enemies);
            return stage;
        }

        // エピソード1: ステージ A, B, C（敵も A, B, C）
        private RunBalance NewBalance()
        {
            var episode = ScriptableObject.CreateInstance<CampaignData>();
            SetPrivateField(episode, "_stages", new[] { NewStage(NewEnemy("A")), NewStage(NewEnemy("B")), NewStage(NewEnemy("C")) });
            var balance = ScriptableObject.CreateInstance<RunBalance>();
            SetPrivateField(balance, "_episodes", new[] { episode });
            return balance;
        }

        private RunState NewChallengeRun(int stageIndex, int seed)
        {
            var run = new RunState();
            run.RunMode.StartChallenge(ChallengeType.Endless, 0, seed);
            run.Progress.Restore(stageIndex, 0);
            return run;
        }
    }
}
