using System.IO;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using ToriStudio.MemoryRogue.Common.PackageImpl.LocalData;
using ToriStudio.MemoryRogue.Features.Cards;
using ToriStudio.MemoryRogue.Features.Run.Campaign;
using ToriStudio.MemoryRogue.Features.Run.Challenge;

namespace ToriStudio.MemoryRogue.Tests.EditMode
{
    /// <summary>
    /// クリア記録（clear.sav）の読み書き。一時フォルダに書き、Reload で作り直して読み込む（再起動のつもり）
    /// </summary>
    public sealed class ClearRecordRepositoryTests
    {
        private static readonly CampaignScoreRule ScoreRule = new CampaignScoreRule(1, 1000, new[] { 0, 150, 350, 600, 900, 1200, 1600, 2000 }, CampaignRank.S, CampaignRank.B);

        private string _directory;
        private ClearRecordRepository _records;

        [SetUp]
        public void SetUp()
        {
            _directory = Path.Combine(
                Path.GetTempPath(),
                "MemoryRogueClearTests_" + System.Guid.NewGuid().ToString("N"));
            Reload();
        }

        [TearDown]
        public void TearDown()
        {
            if (Directory.Exists(_directory))
            {
                Directory.Delete(_directory, true);
            }
        }

        [Test]
        public void RecordClear_AppendsRecords()
        {
            _records.RecordClear(CampaignResultCalculator.Calculate(1500, 0, ScoreRule), 0, new CardData[0]);
            _records.RecordClear(CampaignResultCalculator.Calculate(200, 1, ScoreRule), 0, new CardData[0]);
            Reload();

            var clears = _records.Data.clears;
            Assert.AreEqual(2, clears.Count);
            Assert.AreEqual(1500, clears[0].score);
            Assert.AreEqual("S", clears[0].rank);
            Assert.AreEqual("Best", clears[0].route);
            Assert.AreEqual(1, clears[1].backupBoostCount);
        }

        // クリア記録には、どのエピソードをクリアしたかが残る
        [Test]
        public void RecordClear_RecordsTheEpisode()
        {
            _records.RecordClear(CampaignResultCalculator.Calculate(500, 0, ScoreRule), 1, new CardData[0]);
            Reload();

            var data = _records.Data;
            Assert.AreEqual(1, data.clears[0].episodeIndex);
            Assert.IsTrue(data.HasCleared(1));
            Assert.IsFalse(data.HasCleared(0));
            Assert.IsFalse(data.HasCleared(2));
        }

        // 版 1 のクリア記録（エピソードを持たない）は、エピソード1のクリアとして読める
        [Test]
        public void ClearData_Version1_CountsAsEpisode1()
        {
            var data = JsonUtility.FromJson<CampaignClearData>("{\"version\":1,\"clears\":[{\"score\":900,\"rank\":\"A\"}]}");

            Assert.IsTrue(data.HasCleared(0));
            Assert.IsFalse(data.HasCleared(1));
        }

        // ユーザーデータの削除: クリア記録が消え、エピソードの解放も最初に戻る
        [Test]
        public void Delete_RemovesEveryRecord()
        {
            _records.RecordClear(CampaignResultCalculator.Calculate(500, 0, ScoreRule), 0, new CardData[0]);
            Assert.IsTrue(_records.Data.HasCleared(0));

            _records.Delete();
            Assert.AreEqual(0, _records.Data.clears.Count);
            Reload();
            Assert.IsFalse(_records.Data.HasCleared(0));
        }

        // チャレンジの最高到達階層は上がるだけで下がらない。踏破は残る。チャレンジごとに別
        [Test]
        public void RecordChallenge_KeepsTheBestPerChallenge()
        {
            var none = new CardData[0];
            Assert.AreEqual(0, _records.RecordChallenge(ChallengeType.Normal, 15, false, none));
            Assert.AreEqual(15, _records.Data.FindChallenge("Normal").bestLayer);
            Assert.IsFalse(_records.Data.FindChallenge("Normal").cleared);

            Assert.AreEqual(15, _records.RecordChallenge(ChallengeType.Normal, 9, false, none));
            Assert.AreEqual(15, _records.Data.FindChallenge("Normal").bestLayer);

            Assert.AreEqual(15, _records.RecordChallenge(ChallengeType.Normal, 30, true, none));
            Reload();
            Assert.AreEqual(30, _records.Data.FindChallenge("Normal").bestLayer);
            Assert.IsTrue(_records.Data.FindChallenge("Normal").cleared);

            Assert.AreEqual(0, _records.RecordChallenge(ChallengeType.Hard, 4, false, none));
            Assert.AreEqual(4, _records.Data.FindChallenge("Hard").bestLayer);
        }

        // 版 5 以前のエンドレスの最高到達階層は、エンドレスの記録として読める
        [Test]
        public void Load_MovesTheOldEndlessBestIntoChallengeRecords()
        {
            var json = JsonUtility.ToJson(new CampaignClearData { version = 5, endlessBestLayer = 42 });
            TestSaveStores.Files(_directory).WriteEncrypted(ClearRecordRepository.FileName, json);

            Reload();

            Assert.AreEqual(42, _records.Data.FindChallenge("Endless").bestLayer);
        }

        // 手に入れたカードは記録に残り、所持から外れても消えない
        [Test]
        public void RecordDiscoveredCards_KeepsEveryCardOnce()
        {
            var catalog = LoadCatalog();
            var attack = catalog.Find("Attack");
            var heal = catalog.Find("Heal");
            _records.RecordDiscoveredCards(new[] { attack, heal, attack });
            _records.RecordDiscoveredCards(new[] { attack });
            Reload();

            CollectionAssert.AreEquivalent(new[] { "Attack", "Heal" }, _records.Data.discoveredCards);
        }

        private void Reload()
        {
            _records = new ClearRecordRepository(TestSaveStores.Cipher(_directory));
            _records.Load();
        }

        private CardCatalog LoadCatalog()
        {
            return AssetDatabase.LoadAssetAtPath<CardCatalog>("Assets/ScriptableObjects/CardCatalog.asset");
        }
    }
}
