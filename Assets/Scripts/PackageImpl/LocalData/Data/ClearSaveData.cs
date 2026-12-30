using System;
using System.Collections.Generic;

namespace ToriStudio.MemoryRogue.PackageImpl.LocalData
{
    /// <summary>
    /// クリア記録（ClearRecords）を clear.sav に保存する形。JsonUtility で読み書きするので、公開フィールドだけで持つ。
    /// 記録の決まりは持たない。フィールドの名前は書かれたセーブが使っているので変えないこと。
    /// </summary>
    [Serializable]
    public sealed class ClearSaveData
    {
        // 形を変えたら上げ、古い版の読み方を ClearRecordMapper に足す。版ごとに足したもの（古い版は既定値で読める）:
        // 2: SavedClear.episodeIndex（1 は 0 = エピソード1）。3: endlessBestLayer。4: discoveredCards。5: discoveredEnemies。
        // 6: challengeRecords（5 以前の endlessBestLayer はエンドレスの記録として読み替える）
        public const int CurrentVersion = 6;

        public int version = CurrentVersion;
        public List<SavedClear> clears = new List<SavedClear>();

        // 版 3〜5 だけが使う。版 6 からは challengeRecords に入る
        public int endlessBestLayer;

        public List<SavedChallenge> challengeRecords = new List<SavedChallenge>();

        // CardData.Id
        public List<string> discoveredCards = new List<string>();

        // EnemyData.Id
        public List<string> discoveredEnemies = new List<string>();
    }

    /// <summary>
    /// ストーリーのクリア1回分（EpisodeClear）を保存する形。
    /// </summary>
    [Serializable]
    public sealed class SavedClear
    {
        // ISO 8601
        public string clearedAt;
        // 0始まり
        public int episodeIndex;
        public int score;
        // 列挙の並びが変わっても読めるよう名前で持つ
        public string rank;
        // EndingRoute の名前
        public string route;
        public int remainingTokens;
        public int backupBoostCount;
    }

    /// <summary>
    /// チャレンジ1つぶんの最高記録（ChallengeBest）を保存する形。
    /// </summary>
    [Serializable]
    public sealed class SavedChallenge
    {
        // ChallengeType の名前
        public string type;
        // 1始まり
        public int bestLayer;
        public bool cleared;
    }
}
