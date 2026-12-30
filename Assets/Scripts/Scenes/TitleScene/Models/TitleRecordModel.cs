using System.Collections.Generic;
using ToriStudio.LocalData;
using ToriStudio.MemoryRogue.Common.PackageImpl.LocalData;
using ToriStudio.MemoryRogue.Features.Run;
using ToriStudio.MemoryRogue.Features.Run.Campaign;
using ToriStudio.MemoryRogue.Features.Run.Challenge;
using ToriStudio.MemoryRogue.TitleScene.Helpers;

namespace ToriStudio.MemoryRogue.TitleScene.Models
{
    /// <summary>
    /// タイトルのウインドウが見せる記録（クリア記録・チャレンジの記録・出会った敵）を読み、そこから決まる状態を返す。
    /// エピソードの解放の決まりは EpisodeUnlockRule が持つ。
    /// </summary>
    public sealed class TitleRecordModel
    {
        private readonly LocalDataFacade _localData;
        private readonly RunBalance _balance;
        private readonly EndlessBalance _endlessBalance;

        private RunStateRepository Runs => _localData.Runs();
        private CampaignClearData ClearData => _localData.ClearRecords().Data;

        public TitleRecordModel(LocalDataFacade localData, RunBalance balance, EndlessBalance endlessBalance)
        {
            _localData = localData;
            _balance = balance;
            _endlessBalance = endlessBalance;
        }

        public bool IsEpisodeUnlocked(int index)
        {
            return EpisodeUnlockRule.IsUnlocked(index, ClearData.HasCleared);
        }

        public int GetRequiredEpisode(int index)
        {
            return EpisodeUnlockRule.GetRequiredEpisode(index);
        }

        public CampaignRank? GetBestRank(int index)
        {
            return ClearData.BestRank(index);
        }

        public bool IsChallengeCleared(ChallengeType challenge)
        {
            var record = ClearData.FindChallenge(challenge.ToString());
            return record != null && record.cleared;
        }

        public int GetChallengeBestLayer(ChallengeType challenge)
        {
            var record = ClearData.FindChallenge(challenge.ToString());
            return record != null ? record.bestLayer : 0;
        }

        public ISet<string> LoadDiscoveredCardIds()
        {
            var ids = new HashSet<string>(ClearData.discoveredCards);
            foreach (var mode in Runs.Keys)
            {
                if (!Runs.TryGet(mode, out var run)) continue;
                foreach (var card in run.Deck.OwnedCards)
                {
                    if (card != null && !string.IsNullOrEmpty(card.Id))
                    {
                        ids.Add(card.Id);
                    }
                }
            }
            return ids;
        }

        public ISet<string> LoadDiscoveredEnemyIds()
        {
            var campaign = Runs.TryGet(RunMode.Campaign, out var c) ? c : null;
            var challenge = Runs.TryGet(RunMode.Challenge, out var e) ? e : null;
            return EnemyDiscoveryHelper.Resolve(ClearData, campaign, challenge, _balance, _endlessBalance);
        }
    }
}
