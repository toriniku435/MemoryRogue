using System.IO;
using System.Text.RegularExpressions;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using UnityEngine.TestTools;
using ToriStudio.MemoryRogue.Common.MasterData;
using ToriStudio.MemoryRogue.Common.PackageImpl.LocalData;
using ToriStudio.MemoryRogue.Features.Cards;
using ToriStudio.MemoryRogue.Features.Run;
using ToriStudio.MemoryRogue.Features.Run.Challenge;

namespace ToriStudio.MemoryRogue.Tests.EditMode
{
    /// <summary>
    /// 中断したラン（campaign.sav / endless.sav）の読み書き。本物の保存先（persistentDataPath）は使わず、一時フォルダで読み書きする。
    /// Reload は同じフォルダから作り直して読み込む（再起動のつもり）
    /// </summary>
    public sealed class RunStateRepositoryTests
    {
        private string _directory;
        private RunStateRepository _runs;
        private MasterDataManager _masterData;

        private RunState Current => _runs.Current;

        [SetUp]
        public void SetUp()
        {
            _directory = Path.Combine(
                Path.GetTempPath(),
                "MemoryRogueSaveTests_" + System.Guid.NewGuid().ToString("N"));
            // 再開はカードを MasterDataManager から引き直す（ふだんは GameBoot が渡す）
            _masterData = new MasterDataManager();
            _masterData.Initialize(new MasterDataCatalog[] { LoadCatalog() });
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
        public void TryGet_IsFalse_WhenNothingIsSaved()
        {
            Assert.IsFalse(_runs.TryGet(RunMode.Campaign, out _));
            Assert.IsFalse(_runs.Resume(RunMode.Campaign));
        }

        // 保存して読み直すと、元の状態がそっくり戻る
        [Test]
        public void SaveThenResume_RoundTripsEveryRepository()
        {
            var catalog = LoadCatalog();
            var attack = catalog.Find("Attack");
            var block = catalog.Find("Block");
            _runs.StartCampaign(0);
            Current.Progress.Restore(3, 2);
            Current.Token.Initialize(820);
            Current.Unit.Initialize(160, 12);
            Current.Deck.Initialize(new[] { attack, attack, block }, new[] { attack, attack, attack, block }, new[] { attack, block, block });

            _runs.SaveCurrent(stageCount: 10);
            Reload();

            Assert.IsTrue(_runs.Resume(RunMode.Campaign));
            Assert.AreEqual(10, Current.StageCount);
            Assert.AreEqual(3, Current.Progress.CurrentStageIndex);
            Assert.AreEqual(2, Current.Progress.BackupBoostCount);
            Assert.AreEqual(820, Current.Token.Tokens);
            Assert.AreEqual(160, Current.Unit.MaxHp);
            Assert.AreEqual(12, Current.Unit.MaxMemory);
            CollectionAssert.AreEqual(new[] { attack, attack, block }, Current.Deck.Deck);
            Assert.AreEqual(4, Current.Deck.OwnedCards.Length);
            CollectionAssert.AreEqual(new[] { attack, block, block }, Current.Deck.PurchasedSingles);
        }

        // 版 1（シングル購入を記録する前）のデータは、シングル購入をまだ何も買っていない扱いで読める
        [Test]
        public void Load_Version1_HasNoPurchasedSingles()
        {
            var run = LoadCampaign("{\"version\":1,\"stageIndex\":2,\"maxHp\":100,\"maxMemory\":10,\"deck\":[\"Attack\"],\"ownedCards\":[\"Attack\"]}");

            Assert.AreEqual(1, run.Deck.Deck.Length);
            Assert.AreEqual(0, run.Deck.PurchasedSingles.Length);
        }

        // デッキの一覧とアクティブな番号も、そっくり戻る
        [Test]
        public void SaveThenResume_RoundTripsEveryDeckAndTheActiveIndex()
        {
            var catalog = LoadCatalog();
            var attack = catalog.Find("Attack");
            var block = catalog.Find("Block");
            _runs.StartCampaign(0);
            Current.Deck.Initialize(new[] { new[] { attack }, new CardData[0], new[] { block, block } }, 2, new[] { attack, block, block });

            _runs.SaveCurrent(stageCount: 10);
            Reload();
            Assert.IsTrue(_runs.Resume(RunMode.Campaign));

            Assert.AreEqual(RunDeck.DeckSlotCount, Current.Deck.Decks.Count);
            Assert.AreEqual(2, Current.Deck.ActiveDeckIndex);
            CollectionAssert.AreEqual(new[] { attack }, Current.Deck.Decks[0]);
            Assert.AreEqual(0, Current.Deck.Decks[1].Length);
            CollectionAssert.AreEqual(new[] { block, block }, Current.Deck.Deck);
        }

        // 版 2（デッキが1つだけだった頃）のデータは、そのデッキを1番目のアクティブなデッキとして読む
        [Test]
        public void Load_Version2_PutsTheDeckInTheFirstSlot()
        {
            var run = LoadCampaign("{\"version\":2,\"stageIndex\":0,\"maxHp\":100,\"maxMemory\":10,\"deck\":[\"Attack\",\"Block\"],\"ownedCards\":[\"Attack\",\"Block\"]}");

            Assert.AreEqual(0, run.Deck.ActiveDeckIndex);
            Assert.AreEqual(2, run.Deck.Deck.Length);
            Assert.AreEqual(0, run.Deck.Decks[1].Length);
        }

        // 消した・名前を変えたカードの ID は飛ばして、読める分だけ戻す
        [Test]
        public void Load_SkipsUnknownCardIds()
        {
            WriteEncrypted(RunStateRepository.ProgressFileName, new RunSaveData { deck = new[] { "Attack", "NoSuchCard" }, ownedCards = new[] { "Attack" }, maxHp = 100, maxMemory = 10 });

            LogAssert.Expect(LogType.Warning, new Regex("NoSuchCard"));
            Reload();

            Assert.IsTrue(_runs.TryGet(RunMode.Campaign, out var run));
            Assert.AreEqual(1, run.Deck.Deck.Length);
        }

        [Test]
        public void Delete_RemovesTheSave()
        {
            _runs.SaveCurrent(10);
            _runs.Delete(RunMode.Campaign);
            Assert.IsFalse(_runs.TryGet(RunMode.Campaign, out _));

            Reload();
            Assert.IsFalse(_runs.TryGet(RunMode.Campaign, out _));
        }

        // 壊れたファイルは読まない（例外で止まらない）
        [Test]
        public void Load_SkipsACorruptedFile()
        {
            Directory.CreateDirectory(_directory);
            File.WriteAllText(Path.Combine(_directory, RunStateRepository.ProgressFileName), "{ this is not json");

            LogAssert.Expect(LogType.Error, new Regex(Regex.Escape(RunStateRepository.ProgressFileName)));
            Reload();
            Assert.IsFalse(_runs.TryGet(RunMode.Campaign, out _));
        }

        // 知らない新しい版のデータは、読み違えないよう読まない
        [Test]
        public void Load_SkipsANewerVersion()
        {
            WriteEncrypted(RunStateRepository.ProgressFileName, new RunSaveData { version = RunSaveData.CurrentVersion + 1 });

            Reload();
            Assert.IsFalse(_runs.TryGet(RunMode.Campaign, out _));
        }

        // 遊んでいるエピソードも、保存して戻すとそのまま戻る。版 3 以前の進捗はエピソード1として読める
        [Test]
        public void SaveThenResume_KeepsTheEpisode()
        {
            _runs.StartCampaign(2);
            _runs.SaveCurrent(stageCount: 10);
            Reload();

            Assert.IsTrue(_runs.Resume(RunMode.Campaign));
            Assert.AreEqual(2, Current.Progress.EpisodeIndex);

            var old = LoadCampaign("{\"version\":3,\"stageIndex\":4}");
            Assert.AreEqual(0, old.Progress.EpisodeIndex);
            Assert.AreEqual(4, old.Progress.CurrentStageIndex);
        }

        // 保存したファイルは暗号化されていて、中身が平文では読めない
        [Test]
        public void SavedFile_IsNotPlainText()
        {
            Current.Token.Initialize(820);
            _runs.SaveCurrent(10);

            var bytes = File.ReadAllBytes(Path.Combine(_directory, RunStateRepository.ProgressFileName));
            StringAssert.DoesNotContain("tokens", System.Text.Encoding.UTF8.GetString(bytes));
        }

        // 1バイトでも書き換えられたファイルは読まない
        [Test]
        public void Load_SkipsATamperedFile()
        {
            _runs.SaveCurrent(10);
            var path = Path.Combine(_directory, RunStateRepository.ProgressFileName);
            var bytes = File.ReadAllBytes(path);
            bytes[bytes.Length / 2] ^= 0x01;
            File.WriteAllBytes(path, bytes);

            LogAssert.Expect(LogType.Error, new Regex(Regex.Escape(RunStateRepository.ProgressFileName)));
            Reload();
            Assert.IsFalse(_runs.TryGet(RunMode.Campaign, out _));
        }

        // チャレンジの進捗は別のファイルに書き、ストーリーの進捗を上書きしない
        [Test]
        public void SaveCurrent_Challenge_IsSeparateFromTheCampaign()
        {
            _runs.StartCampaign(0);
            Current.Progress.Restore(2, 0);
            _runs.SaveCurrent(stageCount: 10);

            _runs.StartChallenge(ChallengeType.Hard, 60, 777);
            Current.Progress.Restore(36, 0);
            _runs.SaveCurrent(stageCount: 60);

            Assert.IsTrue(File.Exists(Path.Combine(_directory, RunStateRepository.EndlessProgressFileName)));
            Reload();
            Assert.IsTrue(_runs.TryGet(RunMode.Campaign, out var campaign));
            Assert.IsFalse(campaign.RunMode.IsChallenge);
            Assert.AreEqual(2, campaign.Progress.CurrentStageIndex);
            Assert.IsTrue(_runs.TryGet(RunMode.Challenge, out var challenge));
            Assert.IsTrue(challenge.RunMode.IsChallenge);
            Assert.AreEqual(36, challenge.Progress.CurrentStageIndex);
            Assert.AreEqual(777, challenge.RunMode.ChallengeSeed);
            Assert.AreEqual(ChallengeType.Hard, challenge.RunMode.Challenge);
            Assert.AreEqual(60, challenge.RunMode.ChallengeLayerCount);
        }

        // 別のモードのファイルに紛れ込んだ中身は読まない
        [Test]
        public void Load_SkipsARunInTheOtherModesFile()
        {
            WriteEncrypted(RunStateRepository.EndlessProgressFileName, new RunSaveData { isEndless = false });

            Reload();
            Assert.IsFalse(_runs.TryGet(RunMode.Challenge, out _));
        }

        // 戻すと、モード・チャレンジ・階層数・シードも戻る。版 4 のストーリーはストーリーのまま
        [Test]
        public void Resume_SetsTheRunModeChallengeAndSeed()
        {
            _runs.StartChallenge(ChallengeType.Master, 100, 4242);
            Current.Progress.Restore(12, 0);
            _runs.SaveCurrent(stageCount: 100);
            _runs.StartCampaign(0);
            Reload();

            Assert.IsTrue(_runs.Resume(RunMode.Challenge));
            Assert.IsTrue(Current.RunMode.IsChallenge);
            Assert.AreEqual(ChallengeType.Master, Current.RunMode.Challenge);
            Assert.AreEqual(100, Current.RunMode.ChallengeLayerCount);
            Assert.AreEqual(4242, Current.RunMode.ChallengeSeed);
            Assert.AreEqual(12, Current.Progress.CurrentStageIndex);

            Assert.IsFalse(LoadCampaign("{\"version\":4}").RunMode.IsChallenge);
        }

        // 版 5 のエンドレスの中断データ（チャレンジの種類が無い）は、終わりの無いエンドレスとして戻る
        [Test]
        public void Load_Version5Endless_IsEndlessChallenge()
        {
            WriteEncrypted(
                RunStateRepository.EndlessProgressFileName,
                "{\"version\":5,\"isEndless\":true,\"endlessSeed\":9}");
            Reload();

            Assert.IsTrue(_runs.TryGet(RunMode.Challenge, out var run));
            Assert.IsTrue(run.RunMode.IsChallenge);
            Assert.AreEqual(ChallengeType.Endless, run.RunMode.Challenge);
            Assert.AreEqual(0, run.RunMode.ChallengeLayerCount);
            Assert.AreEqual(9, run.RunMode.ChallengeSeed);
        }

        // ストーリーの中断データを消しても、チャレンジの中断データは残る
        [Test]
        public void Delete_OnlyDeletesThatMode()
        {
            _runs.SaveCurrent(stageCount: 10);
            _runs.StartChallenge(ChallengeType.Endless, 0, 5);
            _runs.SaveCurrent(stageCount: 0);

            _runs.Delete(RunMode.Campaign);
            Reload();

            Assert.IsFalse(_runs.TryGet(RunMode.Campaign, out _));
            Assert.IsTrue(_runs.TryGet(RunMode.Challenge, out _));
        }

        // 新しく始めたランは、保存するまで中断データを置き換えない
        [Test]
        public void StartCampaign_KeepsTheSuspendedRunUntilSaved()
        {
            _runs.StartCampaign(0);
            Current.Token.Initialize(500);
            _runs.SaveCurrent(10);

            _runs.StartCampaign(1);
            Assert.IsTrue(_runs.TryGet(RunMode.Campaign, out var suspended));
            Assert.AreEqual(500, suspended.Token.Tokens);
            Assert.AreNotSame(suspended, Current);
        }

        private void Reload()
        {
            _runs = new RunStateRepository(TestSaveStores.Cipher(_directory), _masterData);
            _runs.Load();
        }

        private void WriteEncrypted(string fileName, RunSaveData data)
        {
            TestSaveStores.Files(_directory).WriteEncrypted(fileName, JsonUtility.ToJson(data));
        }

        private void WriteEncrypted(string fileName, string json)
        {
            TestSaveStores.Files(_directory).WriteEncrypted(fileName, json);
        }

        // 古い形のデータを書いて読み直し、ストーリーの中断データとして戻ったものを返す
        private RunState LoadCampaign(string json)
        {
            WriteEncrypted(RunStateRepository.ProgressFileName, json);
            Reload();
            Assert.IsTrue(_runs.TryGet(RunMode.Campaign, out var run));
            return run;
        }

        private CardCatalog LoadCatalog()
        {
            return AssetDatabase.LoadAssetAtPath<CardCatalog>("Assets/ScriptableObjects/CardCatalog.asset");
        }
    }
}
