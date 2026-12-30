using System;
using System.Collections.Generic;
using ToriStudio.LocalData;
using ToriStudio.MemoryRogue.Features.Cards;
using ToriStudio.MemoryRogue.Features.Run.Campaign;
using ToriStudio.MemoryRogue.Features.Run.Challenge;
using ToriStudio.MemoryRogue.Features.Units;

namespace ToriStudio.MemoryRogue.Common.PackageImpl.LocalData
{
    /// <summary>
    /// クリア記録（clear.sav）: クリアするたびに1件、チャレンジごとの最高到達階層と踏破、一度でも手に入れたカードと戦った敵。
    /// ランをまたいで残る（中断データを消しても消えない）。どれも増えたときだけ書く。
    /// </summary>
    public sealed class ClearRecordRepository : SingleLocalDataRepository<CampaignClearData>
    {
        public const string FileName = "clear.sav";

        public ClearRecordRepository(ISaveStore store) : base(FileName, store)
        {
        }

        protected override CampaignClearData CreateDefault()
        {
            return new CampaignClearData();
        }

        protected override bool TryDeserialize(string text, out CampaignClearData data)
        {
            if (!base.TryDeserialize(text, out data)) return false;
            Upgrade(data);
            return true;
        }

        public void RecordClear(CampaignResult result, int episodeIndex, IEnumerable<CardData> ownedCards)
        {
            MergeDiscovered(Data, ownedCards);
            Data.clears.Add(new CampaignClearRecord
            {
                clearedAt = DateTime.Now.ToString("o"),
                episodeIndex = episodeIndex,
                score = result.Score,
                rank = result.Rank.ToString(),
                route = result.Route.ToString(),
                remainingTokens = result.RemainingTokens,
                backupBoostCount = result.BackupBoostCount,
            });
            Save();
        }

        // 更新する前の最高到達階層を返す（まだ遊んでいなければ 0）
        public int RecordChallenge(
            ChallengeType challenge,
            int reachedLayer,
            bool cleared,
            IEnumerable<CardData> ownedCards)
        {
            var record = Data.FindChallenge(challenge.ToString());
            if (record == null)
            {
                record = new ChallengeRecord { type = challenge.ToString() };
                Data.challengeRecords.Add(record);
            }
            int previousBest = record.bestLayer;
            if (reachedLayer > record.bestLayer)
            {
                record.bestLayer = reachedLayer;
            }
            if (cleared)
            {
                record.cleared = true;
            }
            MergeDiscovered(Data, ownedCards);
            Save();
            return previousBest;
        }

        public void RecordDiscoveredCards(IEnumerable<CardData> cards)
        {
            if (MergeDiscovered(Data, cards))
            {
                Save();
            }
        }

        public void RecordDiscoveredEnemies(IEnumerable<EnemyData> enemies)
        {
            bool added = false;
            foreach (var enemy in enemies)
            {
                if (enemy == null || string.IsNullOrEmpty(enemy.Id) || Data.discoveredEnemies.Contains(enemy.Id)) continue;
                Data.discoveredEnemies.Add(enemy.Id);
                added = true;
            }
            if (added)
            {
                Save();
            }
        }

        private void Upgrade(CampaignClearData data)
        {
            data.clears ??= new List<CampaignClearRecord>();
            data.discoveredCards ??= new List<string>();
            data.discoveredEnemies ??= new List<string>();
            data.challengeRecords ??= new List<ChallengeRecord>();
            // 版 5 以前のエンドレスの最高到達階層を、チャレンジの記録へ読み替える
            if (data.endlessBestLayer > 0 && data.FindChallenge(ChallengeType.Endless.ToString()) == null)
            {
                data.challengeRecords.Add(new ChallengeRecord { type = ChallengeType.Endless.ToString(), bestLayer = data.endlessBestLayer });
            }
            data.endlessBestLayer = 0;
            // 中身を書き換えたときに新しい版で書かれるように（版 1 の記録は episodeIndex 0 のまま読める）
            data.version = CampaignClearData.CurrentVersion;
        }

        private bool MergeDiscovered(CampaignClearData data, IEnumerable<CardData> cards)
        {
            bool added = false;
            foreach (var card in cards)
            {
                if (card == null || string.IsNullOrEmpty(card.Id) || data.discoveredCards.Contains(card.Id)) continue;
                data.discoveredCards.Add(card.Id);
                added = true;
            }
            return added;
        }
    }
}
