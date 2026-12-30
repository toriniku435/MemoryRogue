using System;
using System.Collections.Generic;
using ToriStudio.MemoryRogue.Features.Cards;
using ToriStudio.MemoryRogue.Features.Run.Campaign;
using ToriStudio.MemoryRogue.Features.Run.Challenge;
using ToriStudio.MemoryRogue.Features.Units;

namespace ToriStudio.MemoryRogue.Features.Run.Records
{
    /// <summary>
    /// ランをまたいで残る記録と、その決まり: ストーリーのクリア、チャレンジの最高到達階層と踏破、一度でも手に入れたカードと戦った敵。
    /// 増えるだけで、減ることは無い。いつ書き出すかと保存する形は知らない。
    /// </summary>
    public sealed class ClearRecords
    {
        private readonly List<EpisodeClear> _clears = new List<EpisodeClear>();
        private readonly List<ChallengeBest> _challenges = new List<ChallengeBest>();
        private readonly List<string> _discoveredCardIds = new List<string>();
        private readonly List<string> _discoveredEnemyIds = new List<string>();

        public IReadOnlyList<EpisodeClear> Clears => _clears;
        public IReadOnlyList<ChallengeBest> Challenges => _challenges;
        public IReadOnlyList<string> DiscoveredCardIds => _discoveredCardIds;
        public IReadOnlyList<string> DiscoveredEnemyIds => _discoveredEnemyIds;

        public ClearRecords()
        {
        }

        public ClearRecords(
            IEnumerable<EpisodeClear> clears,
            IEnumerable<ChallengeBest> challenges,
            IEnumerable<string> discoveredCardIds,
            IEnumerable<string> discoveredEnemyIds)
        {
            _clears.AddRange(clears);
            _challenges.AddRange(challenges);
            _discoveredCardIds.AddRange(discoveredCardIds);
            _discoveredEnemyIds.AddRange(discoveredEnemyIds);
        }

        public bool HasCleared(int episodeIndex)
        {
            return _clears.Exists(clear => clear.EpisodeIndex == episodeIndex);
        }

        // まだクリアしていなければ null
        public CampaignRank? BestRank(int episodeIndex)
        {
            CampaignRank? best = null;
            foreach (var clear in _clears)
            {
                if (clear.EpisodeIndex != episodeIndex || clear.Rank == null) continue;
                if (best == null || clear.Rank > best)
                {
                    best = clear.Rank;
                }
            }
            return best;
        }

        public bool IsChallengeCleared(ChallengeType challenge)
        {
            return Find(challenge)?.IsCleared ?? false;
        }

        // まだ遊んでいなければ 0
        public int BestLayerOf(ChallengeType challenge)
        {
            return Find(challenge)?.BestLayer ?? 0;
        }

        public void RecordClear(
            CampaignResult result,
            int episodeIndex,
            IEnumerable<CardData> ownedCards,
            DateTime clearedAt)
        {
            _clears.Add(new EpisodeClear(
                clearedAt,
                episodeIndex,
                result.Score,
                result.Rank,
                result.Route,
                result.RemainingTokens,
                result.BackupBoostCount));
            DiscoverCards(ownedCards);
        }

        // 最高到達階層は深くなったときだけ変わり、一度踏破したことは消えない
        public ChallengeResult RecordChallenge(
            ChallengeType challenge,
            int reachedLayer,
            bool isCleared,
            IEnumerable<CardData> ownedCards)
        {
            reachedLayer = Math.Max(1, reachedLayer);
            int previousBest = BestLayerOf(challenge);
            var best = new ChallengeBest(
                challenge,
                Math.Max(previousBest, reachedLayer),
                isCleared || IsChallengeCleared(challenge));
            int index = _challenges.FindIndex(record => record.Challenge == challenge);
            if (index >= 0)
            {
                _challenges[index] = best;
            }
            else
            {
                _challenges.Add(best);
            }
            DiscoverCards(ownedCards);
            return new ChallengeResult(challenge, reachedLayer, isCleared, best.BestLayer, reachedLayer > previousBest);
        }

        // 新しいものがあったか
        public bool DiscoverCards(IEnumerable<CardData> cards)
        {
            bool added = false;
            foreach (var card in cards)
            {
                added |= card != null && AddOnce(_discoveredCardIds, card.Id);
            }
            return added;
        }

        // 新しいものがあったか
        public bool DiscoverEnemies(IEnumerable<EnemyData> enemies)
        {
            bool added = false;
            foreach (var enemy in enemies)
            {
                added |= enemy != null && AddOnce(_discoveredEnemyIds, enemy.Id);
            }
            return added;
        }

        private ChallengeBest Find(ChallengeType challenge)
        {
            return _challenges.Find(record => record.Challenge == challenge);
        }

        private bool AddOnce(List<string> ids, string id)
        {
            if (string.IsNullOrEmpty(id) || ids.Contains(id)) return false;
            ids.Add(id);
            return true;
        }
    }
}
