using System.IO;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using ToriStudio.LocalData;
using ToriStudio.MemoryRogue.Common.PackageImpl.LocalData;
using ToriStudio.MemoryRogue.Features.Cards;
using ToriStudio.MemoryRogue.Features.Run;
using ToriStudio.MemoryRogue.Features.Run.Campaign;
using ToriStudio.MemoryRogue.TitleScene.Models;

namespace ToriStudio.MemoryRogue.Tests.EditMode
{
    /// <summary>
    /// エピソードの解放の決まり。本物の保存先は使わず、一時フォルダにクリア記録を書いてから聞く
    /// </summary>
    public sealed class TitleRecordModelTests
    {
        private string _directory;
        private LocalDataFacade _localData;
        private ClearRecordRepository _records;
        private RunStateRepository _runs;
        private RunBalance _emptyBalance;

        [SetUp]
        public void SetUp()
        {
            _directory = Path.Combine(
                Path.GetTempPath(),
                "MemoryRogueTitleRecordTests_" + System.Guid.NewGuid().ToString("N"));
            _localData = TestSaveStores.CreateLocalData(_directory);
            _records = _localData.ClearRecords();
            _runs = _localData.Runs();
            _emptyBalance = ScriptableObject.CreateInstance<RunBalance>();
        }

        [TearDown]
        public void TearDown()
        {
            if (Directory.Exists(_directory))
            {
                Directory.Delete(_directory, true);
            }
            Object.DestroyImmediate(_emptyBalance);
        }

        // エピソード1は、何もクリアしていなくても遊べる
        [Test]
        public void Episode1_IsAlwaysOpen()
        {
            Assert.IsTrue(CreateModel(LoadBalance()).IsEpisodeUnlocked(0));
        }

        // エピソード2はエピソード1を、エピソード3はエピソード2をクリアするまで選べない
        [Test]
        public void LaterEpisodes_NeedThePreviousOneCleared()
        {
            var balance = LoadBalance();
            Assert.IsFalse(CreateModel(balance).IsEpisodeUnlocked(1));

            RecordClear(0);
            var model = CreateModel(balance);
            Assert.IsTrue(model.IsEpisodeUnlocked(1));
            Assert.IsFalse(model.IsEpisodeUnlocked(2), "エピソード1だけでは3は選べない");

            RecordClear(1);
            Assert.IsTrue(CreateModel(balance).IsEpisodeUnlocked(2));
        }

        // 条件はひとつ前のエピソードだけ
        [Test]
        public void OnlyThePreviousEpisodeCounts()
        {
            RecordClear(1);
            Assert.IsTrue(CreateModel(LoadBalance()).IsEpisodeUnlocked(2));
        }

        // クリア記録はメモリ上のものを見るので、記録したらすぐ反映される
        [Test]
        public void ClearData_FollowsTheRecordAtOnce()
        {
            var model = CreateModel(LoadBalance());
            Assert.IsFalse(model.IsEpisodeUnlocked(1));

            RecordClear(0);
            Assert.IsTrue(model.IsEpisodeUnlocked(1));
        }

        [Test]
        public void RequiredEpisode_IsThePreviousOne()
        {
            var model = CreateModel(_emptyBalance);
            Assert.AreEqual(-1, model.GetRequiredEpisode(0));
            Assert.AreEqual(0, model.GetRequiredEpisode(1));
            Assert.AreEqual(1, model.GetRequiredEpisode(2));
        }

        // エピソード1〜3にステージがある、本物のバランス
        private RunBalance LoadBalance()
        {
            return AssetDatabase.LoadAssetAtPath<RunBalance>("Assets/ScriptableObjects/RunBalance.asset");
        }

        private TitleRecordModel CreateModel(RunBalance balance)
        {
            return new TitleRecordModel(_localData, balance, null);
        }

        private void RecordClear(int episodeIndex)
        {
            _records.RecordClear(
                new CampaignResult(0, 0, 0, 0, 0, CampaignRank.E, EndingRoute.Normal),
                episodeIndex,
                new CardData[0]);
        }
    }
}
