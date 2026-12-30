using System.Linq;
using NUnit.Framework;
using UnityEditor;
using ToriStudio.MemoryRogue.Features.CardPacks;
using ToriStudio.MemoryRogue.Features.Run;
using ToriStudio.MemoryRogue.Features.Run.Campaign;
using ToriStudio.MemoryRogue.Editor.RunSimulation;

namespace ToriStudio.MemoryRogue.Tests.EditMode
{
    /// <summary>
    /// ストーリーを通すシミュレータ: 同じ条件とシードで同じ結果になること、どの使い方でも最後まで進むこと、集計。
    /// 本物のバランスを使うが、踏破率そのものは調整で変わるので確かめない。
    /// </summary>
    public sealed class RunSimulationTests
    {
        [Test]
        public void SameCondition_GivesTheSameResults()
        {
            var condition = NewCondition(RunSpendingPolicy.Alternate, trialCount: 2);

            var first = new RunSimulationRunner(condition).RunAll();
            var second = new RunSimulationRunner(condition).RunAll();

            for (int i = 0; i < first.Count; i++)
            {
                Assert.AreEqual(first[i].IsCleared, second[i].IsCleared);
                Assert.AreEqual(first[i].Score.RemainingTokens, second[i].Score.RemainingTokens);
                CollectionAssert.AreEqual(first[i].DefeatCounts, second[i].DefeatCounts);
            }
        }

        [Test]
        public void EveryPolicy_EndsByClearingOrGivingUp([Values] RunSpendingPolicy spending)
        {
            var condition = NewCondition(spending, trialCount: 1);

            var result = new RunSimulationRunner(condition).RunAll().Single();

            Assert.AreEqual(result.DefeatCounts.Sum(), result.Score.BackupBoostCount);
            if (result.IsCleared)
            {
                Assert.AreEqual(condition.Stages.Count, result.DefeatCounts.Count);
            }
            else
            {
                Assert.AreEqual(condition.MaxDefeatsPerStage, result.DefeatCounts.Last());
            }
        }

        // 使わなければ能力は始まりのまま、強化を優先すれば上がる
        [Test]
        public void Spending_ChangesTheUnit()
        {
            var none = new RunSimulationRunner(NewCondition(RunSpendingPolicy.None, 1)).RunAll().Single();
            var upgraded = new RunSimulationRunner(NewCondition(RunSpendingPolicy.UpgradeFirst, 1)).RunAll().Single();

            Assert.AreEqual(Balance.StartMaxHp, none.MaxHp);
            Assert.AreEqual(Balance.StartMaxMemory, none.MaxMemory);
            Assert.Greater(upgraded.MaxHp, none.MaxHp);
        }

        // 4回中: 無敗で踏破、2番目で1敗して踏破、2番目で諦めた、1番目で諦めた
        [Test]
        public void Report_CountsEachStageOverTheRunsThatReachedIt()
        {
            var report = new RunSimulationReport(
                new[]
                {
                    NewResult(true, CampaignRank.S, 0, 0),
                    NewResult(true, CampaignRank.E, 0, 1),
                    NewResult(false, CampaignRank.E, 0, 3),
                    NewResult(false, CampaignRank.E, 3),
                },
                stageCount: 2);

            Assert.AreEqual(0.5f, report.ClearRate.Rate, 0.001f);
            Assert.AreEqual(0.25f, report.FlawlessClearRate, 0.001f);
            Assert.AreEqual(0.75f, report.Stages[0].FirstTryWinRate, 0.001f);
            Assert.AreEqual(0.75f, report.Stages[1].ReachRate, 0.001f);
            Assert.AreEqual(1f / 3f, report.Stages[1].FirstTryWinRate, 0.001f);
            Assert.AreEqual(4f / 3f, report.Stages[1].AverageDefeatCount, 0.001f);
            Assert.AreEqual(1f / 3f, report.Stages[1].GiveUpRate, 0.001f);
            Assert.AreEqual(0.25f, report.RankRate(CampaignRank.E), 0.001f, "踏破しなかったランは入らない");
        }

        private RunBalance Balance => AssetDatabase.LoadAssetAtPath<RunBalance>("Assets/ScriptableObjects/RunBalance.asset");

        private RunSimulationCondition NewCondition(RunSpendingPolicy spending, int trialCount)
        {
            var pack = AssetDatabase.FindAssets("StarterPack t:" + nameof(CardPackData))
                .Select(guid => AssetDatabase.LoadAssetAtPath<CardPackData>(AssetDatabase.GUIDToAssetPath(guid)))
                .First();
            return new RunSimulationCondition(
                Balance,
                episodeIndex: 0,
                spending,
                pack,
                spendsOnlyAfterDefeat: false,
                deckStyle: null,
                maxDefeatsPerStage: 3,
                trialCount,
                baseSeed: 1);
        }

        private RunSimulationResult NewResult(bool isCleared, CampaignRank rank, params int[] defeatCounts)
        {
            var score = new CampaignResult(0, defeatCounts.Sum(), 0, 0, 0, rank, EndingRoute.Bad);
            return new RunSimulationResult(0, isCleared, defeatCounts, 100, 10, score);
        }
    }
}
