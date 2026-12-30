using NUnit.Framework;
using ToriStudio.MemoryRogue.Features.Cards;
using ToriStudio.MemoryRogue.Features.Run.Campaign;
using ToriStudio.MemoryRogue.Features.Run.Challenge;
using ToriStudio.MemoryRogue.Features.Run.Records;

namespace ToriStudio.MemoryRogue.Tests.EditMode
{
    /// <summary>
    /// クリア記録の決まり: エピソードごとの一番良いランク、チャレンジの最高到達階層と踏破
    /// </summary>
    public sealed class ClearRecordsTests
    {
        private static readonly CardData[] NoCards = new CardData[0];

        [Test]
        public void BestRank_IsNullUntilCleared()
        {
            Assert.IsNull(new ClearRecords().BestRank(0));
        }

        // 同じエピソードを何度クリアしても、一番良いランクを返す。ほかのエピソードの記録は混ぜない
        [Test]
        public void BestRank_IsTheBestOfThatEpisode()
        {
            var records = WithClears(
                NewClear(0, CampaignRank.B),
                NewClear(0, CampaignRank.S),
                NewClear(0, CampaignRank.A),
                NewClear(1, CampaignRank.SSS));

            Assert.AreEqual(CampaignRank.S, records.BestRank(0));
            Assert.AreEqual(CampaignRank.SSS, records.BestRank(1));
            Assert.IsNull(records.BestRank(2));
        }

        // ランクが読めなかった記録も、クリアしたことには数える
        [Test]
        public void AClearWithoutARank_StillCountsAsCleared()
        {
            var records = WithClears(NewClear(0, null), NewClear(1, null), NewClear(1, CampaignRank.D));

            Assert.IsTrue(records.HasCleared(0));
            Assert.IsNull(records.BestRank(0));
            Assert.AreEqual(CampaignRank.D, records.BestRank(1));
        }

        [Test]
        public void RecordChallenge_IsANewRecordOnlyWhenDeeper()
        {
            var records = new ClearRecords();
            Assert.IsTrue(records.RecordChallenge(ChallengeType.Endless, 15, false, NoCards).IsNewRecord);

            var deeper = records.RecordChallenge(ChallengeType.Endless, 23, false, NoCards);
            Assert.IsTrue(deeper.IsNewRecord);
            Assert.AreEqual(23, deeper.BestLayer);

            var same = records.RecordChallenge(ChallengeType.Endless, 23, false, NoCards);
            Assert.IsFalse(same.IsNewRecord);

            var shallower = records.RecordChallenge(ChallengeType.Endless, 9, false, NoCards);
            Assert.IsFalse(shallower.IsNewRecord);
            Assert.AreEqual(9, shallower.ReachedLayer);
            Assert.AreEqual(23, shallower.BestLayer);
            Assert.AreEqual(23, records.BestLayerOf(ChallengeType.Endless));
        }

        // 踏破したあとに負けても、踏破したことは消えない（その回の結果は踏破ではない）
        [Test]
        public void RecordChallenge_KeepsClearedAfterALaterDefeat()
        {
            var records = new ClearRecords();
            records.RecordChallenge(ChallengeType.Normal, 30, true, NoCards);

            Assert.IsFalse(records.RecordChallenge(ChallengeType.Normal, 4, false, NoCards).IsCleared);
            Assert.IsTrue(records.IsChallengeCleared(ChallengeType.Normal));
            Assert.IsFalse(records.IsChallengeCleared(ChallengeType.Hard));
            Assert.AreEqual(0, records.BestLayerOf(ChallengeType.Hard));
        }

        private ClearRecords WithClears(params EpisodeClear[] clears)
        {
            return new ClearRecords(clears, new ChallengeBest[0], new string[0], new string[0]);
        }

        private EpisodeClear NewClear(int episodeIndex, CampaignRank? rank)
        {
            return new EpisodeClear(default, episodeIndex, 0, rank, null, 0, 0);
        }
    }
}
