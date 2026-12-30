using System;
using ToriStudio.MemoryRogue.Features.Run.Challenge;

namespace ToriStudio.MemoryRogue.Common.PackageImpl.LocalData
{
    /// <summary>
    /// 中断したランの進捗（campaign.sav / endless.sav）。JsonUtility で読み書きするので、公開フィールドだけで持つ。
    /// カードはアセットの参照ではなく CardData.Id で持ち、読み込むときに MasterDataManager から引き直す。
    /// </summary>
    [Serializable]
    public sealed class RunSaveData
    {
        // 形を変えたら上げ、古い版の読み方を RunStateRepository / RunStateMapper に足す。版ごとに足したもの（古い版は既定値で読める）:
        // 2: purchasedSingles。3: decks / activeDeckIndex（2 以前は deck を1番目のデッキとして読む）。4: episodeIndex。
        // 5: isEndless / endlessSeed。6: challengeType / challengeLayerCount（5 のエンドレスはエンドレスとして読む）
        public const int CurrentVersion = 6;

        public int version = CurrentVersion;

        // ISO 8601。再開の確認に出すだけ
        public string savedAt;

        // 0始まり
        public int episodeIndex;

        // チャレンジの進捗か（チャレンジは endless.sav に書く）。名前はエンドレスしか無かったころのまま
        public bool isEndless;

        public int endlessSeed;

        // 空ならエンドレス
        public string challengeType = "";

        // 0 は終わり無し
        public int challengeLayerCount;

        public int stageIndex;

        // タイトルはキャンペーンのアセットを持たないので、「LAYER 04 / 10」と出すために持つ。終わり無しは 0
        public int stageCount;

        public int backupBoostCount;
        public int tokens;
        public int maxHp;
        public int maxMemory;
        // アクティブなデッキ。版 2 以前はこれだけを持っていた（版 3 でも同じものを入れておく）
        public string[] deck = new string[0];

        // 空のデッキも並ぶ
        public SavedDeck[] decks = new SavedDeck[0];

        // decks の添字
        public int activeDeckIndex;

        public string[] ownedCards = new string[0];

        // 1種類あたりの上限を数えるため
        public string[] purchasedSingles = new string[0];

        // 名前が無い・読めなければエンドレス。JsonUtility はプロパティを書かないので保存はされない
        public ChallengeType ChallengeType => Enum.TryParse(
            challengeType,
            out ChallengeType type) ? type : ChallengeType.Endless;
    }

    /// <summary>デッキ1つ（JsonUtility は配列の配列を書けないので、クラスに包む）。</summary>
    [Serializable]
    public sealed class SavedDeck
    {
        public string[] cards = new string[0];
    }
}
