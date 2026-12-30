using System.IO;
using NUnit.Framework;
using UnityEditor;
using ToriStudio.MemoryRogue.Features.Cards;
using ToriStudio.MemoryRogue.Features.Run.Campaign;
using ToriStudio.MemoryRogue.Features.Run.Challenge;
using ToriStudio.MemoryRogue.PackageImpl.LocalData;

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

            var clears = _records.Data.Clears;
            Assert.AreEqual(2, clears.Count);
            Assert.AreEqual(1500, clears[0].Score);
            Assert.AreEqual(CampaignRank.S, clears[0].Rank);
            Assert.AreEqual(EndingRoute.Best, clears[0].Route);
            Assert.AreEqual(1, clears[1].BackupBoostCount);
        }

        // クリア記録には、どのエピソードをクリアしたかが残る
        [Test]
        public void RecordClear_RecordsTheEpisode()
        {
            _records.RecordClear(CampaignResultCalculator.Calculate(500, 0, ScoreRule), 1, new CardData[0]);
            Reload();

            var data = _records.Data;
            Assert.AreEqual(1, data.Clears[0].EpisodeIndex);
            Assert.IsTrue(data.HasCleared(1));
            Assert.IsFalse(data.HasCleared(0));
            Assert.IsFalse(data.HasCleared(2));
        }

        // 版 1 のクリア記録（エピソードを持たない）は、エピソード1のクリアとして読める
        [Test]
        public void Load_Version1_CountsAsEpisode1()
        {
            WriteFile("{\"version\":1,\"clears\":[{\"score\":900,\"rank\":\"A\"}]}");
            Reload();

            Assert.IsTrue(_records.Data.HasCleared(0));
            Assert.IsFalse(_records.Data.HasCleared(1));
            Assert.AreEqual(CampaignRank.A, _records.Data.BestRank(0));
        }

        // いまの版のセーブは、読んで書き直しても同じ中身のまま（フィールドの名前と形を変えると、書かれたセーブが読めなくなる）
        [Test]
        public void SaveFormat_StaysTheSame()
        {
            const string json = "{\"version\":6,"
                + "\"clears\":[{\"clearedAt\":\"2026-10-01T12:34:56.0000000\",\"episodeIndex\":1,\"score\":1500,"
                + "\"rank\":\"S\",\"route\":\"Best\",\"remainingTokens\":2500,\"backupBoostCount\":1}],"
                + "\"endlessBestLayer\":0,"
                + "\"challengeRecords\":[{\"type\":\"Normal\",\"bestLayer\":30,\"cleared\":true},"
                + "{\"type\":\"Endless\",\"bestLayer\":42,\"cleared\":false}],"
                + "\"discoveredCards\":[\"Attack\",\"Heal\"],"
                + "\"discoveredEnemies\":[\"Trojan\"]}";
            WriteFile(json);
            Reload();

            _records.Save();

            Assert.IsTrue(TestSaveStores.Files(_directory).TryReadEncrypted(ClearRecordRepository.FileName, out var saved));
            Assert.AreEqual(json, saved);
        }

        // 読めないランクの名前（値の名前を変えた古い記録など）でも、クリアしたことは残る
        [Test]
        public void Load_KeepsAClearWhoseRankCannotBeRead()
        {
            WriteFile("{\"version\":6,\"clears\":[{\"episodeIndex\":0,\"rank\":\"Z\",\"route\":\"Z\"}]}");
            Reload();
            _records.Save();
            Reload();

            Assert.IsTrue(_records.Data.HasCleared(0));
            Assert.IsNull(_records.Data.BestRank(0));
        }

        // ユーザーデータの削除: クリア記録が消え、エピソードの解放も最初に戻る
        [Test]
        public void Delete_RemovesEveryRecord()
        {
            _records.RecordClear(CampaignResultCalculator.Calculate(500, 0, ScoreRule), 0, new CardData[0]);
            Assert.IsTrue(_records.Data.HasCleared(0));

            _records.Delete();
            Assert.AreEqual(0, _records.Data.Clears.Count);
            Reload();
            Assert.IsFalse(_records.Data.HasCleared(0));
        }

        // チャレンジの最高到達階層は上がるだけで下がらない。踏破は残る。チャレンジごとに別
        [Test]
        public void RecordChallenge_KeepsTheBestPerChallenge()
        {
            var none = new CardData[0];
            _records.RecordChallenge(ChallengeType.Normal, 15, false, none);
            Assert.IsFalse(_records.Data.IsChallengeCleared(ChallengeType.Normal));

            _records.RecordChallenge(ChallengeType.Normal, 9, false, none);
            Reload();
            Assert.AreEqual(15, _records.Data.BestLayerOf(ChallengeType.Normal));

            _records.RecordChallenge(ChallengeType.Normal, 30, true, none);
            _records.RecordChallenge(ChallengeType.Hard, 4, false, none);
            Reload();
            Assert.AreEqual(30, _records.Data.BestLayerOf(ChallengeType.Normal));
            Assert.IsTrue(_records.Data.IsChallengeCleared(ChallengeType.Normal));
            Assert.AreEqual(4, _records.Data.BestLayerOf(ChallengeType.Hard));
        }

        // 版 5 以前のエンドレスの最高到達階層は、エンドレスの記録として読める
        [Test]
        public void Load_MovesTheOldEndlessBestIntoChallengeRecords()
        {
            WriteFile("{\"version\":5,\"clears\":[],\"endlessBestLayer\":42}");
            Reload();

            Assert.AreEqual(42, _records.Data.BestLayerOf(ChallengeType.Endless));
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

            CollectionAssert.AreEquivalent(new[] { "Attack", "Heal" }, _records.Data.DiscoveredCardIds);
        }

        private void WriteFile(string json)
        {
            TestSaveStores.Files(_directory).WriteEncrypted(ClearRecordRepository.FileName, json);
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
