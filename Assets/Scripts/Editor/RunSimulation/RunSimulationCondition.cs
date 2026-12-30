using System.Collections.Generic;
using ToriStudio.MemoryRogue.Features.CardPacks;
using ToriStudio.MemoryRogue.Features.Cards;
using ToriStudio.MemoryRogue.Features.Run;

namespace ToriStudio.MemoryRogue.Editor.RunSimulation
{
    /// <summary>
    /// ストーリーを通して遊ぶシミュレーションの条件。1回ごとのシードは BaseSeed + 何回目か（0始まり）。
    /// </summary>
    public sealed class RunSimulationCondition
    {
        public RunBalance Balance { get; }
        public int EpisodeIndex { get; }
        public RunSpendingPolicy Spending { get; }

        // 買うチップ。買わない使い方なら null でよい
        public CardPackData Pack { get; }

        // 詰まるまでは貯めておく
        public bool SpendsOnlyAfterDefeat { get; }

        // null なら本編のおまかせ
        public AutoDeckStyleData DeckStyle { get; }

        // 同じステージでこれだけ負けたら、そこで終わりにする
        public int MaxDefeatsPerStage { get; }
        public int TrialCount { get; }
        public int BaseSeed { get; }

        public IReadOnlyList<StageData> Stages { get; }

        public RunSimulationCondition(
            RunBalance balance,
            int episodeIndex,
            RunSpendingPolicy spending,
            CardPackData pack,
            bool spendsOnlyAfterDefeat,
            AutoDeckStyleData deckStyle,
            int maxDefeatsPerStage,
            int trialCount,
            int baseSeed)
        {
            Balance = balance;
            EpisodeIndex = episodeIndex;
            Spending = spending;
            Pack = pack;
            SpendsOnlyAfterDefeat = spendsOnlyAfterDefeat;
            DeckStyle = deckStyle;
            MaxDefeatsPerStage = maxDefeatsPerStage;
            TrialCount = trialCount;
            BaseSeed = baseSeed;
            Stages = balance.GetEpisode(episodeIndex).CreateStages();
        }

        public AutoDeckRule CreateDeckRule()
        {
            return DeckStyle != null ? DeckStyle.CreateRule() : Balance.CreateAutoDeckRule();
        }
    }
}
