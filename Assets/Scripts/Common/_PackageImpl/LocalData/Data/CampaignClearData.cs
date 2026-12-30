using System;
using System.Collections.Generic;
using ToriStudio.MemoryRogue.Features.Run.Campaign;

namespace ToriStudio.MemoryRogue.Common.PackageImpl.LocalData
{
    /// <summary>
    /// クリアの記録（clear.sav）。クリアするたびに1件ずつ増え、チャレンジの記録と、出会ったカード・敵も持つ。
    /// </summary>
    [Serializable]
    public sealed class CampaignClearData
    {
        // 版ごとに足したもの（古い版はそれぞれ既定値で読める）:
        // 2: CampaignClearRecord.episodeIndex（1 は 0 = エピソード1）。3: endlessBestLayer。4: discoveredCards。5: discoveredEnemies。
        // 6: challengeRecords（5 以前の endlessBestLayer はエンドレスの記録として読み替える）
        public const int CurrentVersion = 6;

        public int version = CurrentVersion;
        public List<CampaignClearRecord> clears = new List<CampaignClearRecord>();

        // 版 3〜5。版 6 からは challengeRecords に移す（読むときに読み替える）
        public int endlessBestLayer;

        // 版 6 から
        public List<ChallengeRecord> challengeRecords = new List<ChallengeRecord>();

        // ストーリーかチャレンジで一度でも手に入れたカードの ID。版 4 から
        public List<string> discoveredCards = new List<string>();

        // ストーリーかチャレンジで一度でも戦った敵の ID。版 5 から
        public List<string> discoveredEnemies = new List<string>();

        // まだ無ければ null
        public ChallengeRecord FindChallenge(string type)
        {
            if (challengeRecords == null) return null;
            foreach (var record in challengeRecords)
            {
                if (record != null && record.type == type) return record;
            }
            return null;
        }

        public bool HasCleared(int episodeIndex)
        {
            if (clears == null) return false;
            foreach (var record in clears)
            {
                if (record != null && record.episodeIndex == episodeIndex) return true;
            }
            return false;
        }

        // まだクリアしていなければ null
        public CampaignRank? BestRank(int episodeIndex)
        {
            CampaignRank? best = null;
            if (clears == null) return null;
            foreach (var record in clears)
            {
                if (record == null || record.episodeIndex != episodeIndex) continue;
                if (!Enum.TryParse(record.rank, out CampaignRank rank)) continue;
                if (best == null || rank > best.Value)
                {
                    best = rank;
                }
            }
            return best;
        }
    }

    /// <summary>チャレンジ1つぶんの記録。</summary>
    [Serializable]
    public sealed class ChallengeRecord
    {
        // ChallengeType の名前
        public string type;
        // 1始まり
        public int bestLayer;
        // 終わりの無いエンドレスは常に false
        public bool cleared;
    }

    [Serializable]
    /// <summary>
    /// ストーリーのクリア1回分の記録。
    /// </summary>
    public sealed class CampaignClearRecord
    {
        // ISO 8601
        public string clearedAt;
        // 0始まり。版 2 から
        public int episodeIndex;
        public int score;
        // 列挙の並びが変わっても読めるよう名前で持つ
        public string rank;
        // EndingRoute の名前
        public string route;
        public int remainingTokens;
        public int backupBoostCount;
    }
}
