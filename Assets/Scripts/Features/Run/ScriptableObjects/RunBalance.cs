using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using ToriStudio.MemoryRogue.Features.CardPacks;
using ToriStudio.MemoryRogue.Features.Cards;
using ToriStudio.MemoryRogue.Features.Run.Campaign;
using ToriStudio.MemoryRogue.Foundation.GameData;

namespace ToriStudio.MemoryRogue.Features.Run
{
    /// <summary>
    /// ストーリーのゲームバランス。ステージの並び、開始時の持ち物、ファーストビルド、スコアとランク、ユニット強化、パックとシングルの値段を
    /// ここ1か所に集める（コードの定数やシーンの Inspector に散らさない）。ステージごとの敵と報酬は StageData が持つ。
    /// 別の難易度は、このアセットを複製して別の CampaignData を指す（1つの難易度 = このアセット1つ）。
    /// </summary>
    [CreateAssetMenu(fileName = "RunBalance", menuName = "Campaign/RunBalance")]
    [DataCategory("バランス", 80)]
    public sealed class RunBalance : GameDataAsset
    {
        [Header("ステージ（エピソード1から順に）")]
        // マップのマスの数は、遊んでいるエピソードのステージ数で決まる
        [SerializeField] private CampaignData[] _episodes;

        [Header("開始時")]
        [SerializeField][Min(0)] private int _startTokens = 500;
        [SerializeField][Min(1)] private int _startMaxHp = 100;
        [SerializeField][Min(0)] private int _startMaxMemory = 10;
        // デッキはこれとファーストビルドの中から自動で組む
        [SerializeField] private CardData[] _startOwnedCards = new CardData[0];

        [Header("ファーストビルド（キャンペーンの最初にチップを開け、そこから自動でデッキを組む）")]
        [SerializeField] private CardPackData _firstBuildPack;
        [SerializeField][Min(0)] private int _firstBuildPackCount = 10;
        // 引きが悪くても最低限戦えるよう、パックから出る数のうちこの数だけ確定で入れ、残りを抽選する
        [SerializeField] private CardData[] _firstBuildGuaranteed = new CardData[0];
        // 合計はデッキの規定枚数（DeckRule.MaxDeckSize）にそろえる
        [SerializeField][Min(0)] private int _autoDeckAttackCount = 10;
        [SerializeField][Min(0)] private int _autoDeckDefenseCount = 6;
        [SerializeField][Min(0)] private int _autoDeckSupportCount = 4;

        [Header("スコアとランク")]
        [SerializeField][Min(0)] private int _pointsPerToken = 1;
        // わざと負けて稼ぐと必ず損をするよう、1回の支援で得られるトークンより大きくしておく
        [SerializeField][Min(0)] private int _penaltyPerBackupBoost = 1000;
        // E, D, C, B, A, S, SS, SSS の順（上がるほど大きく）
        [SerializeField] private int[] _rankMinScores = { 0, 150, 350, 600, 900, 1200, 1600, 2000 };
        [SerializeField] private CampaignRank _bestRouteFrom = CampaignRank.S;
        [SerializeField] private CampaignRank _normalRouteFrom = CampaignRank.B;

        [Header("ユニット強化（次の1段の値段 = 基礎 + 増分 × 今の段）")]
        [SerializeField][Min(1)] private int _hpStep = 20;
        [SerializeField][Min(1)] private int _hpLimit = 300;
        [SerializeField][Min(0)] private int _hpBaseCost = 40;
        [SerializeField][Min(0)] private int _hpCostPerLevel = 10;
        [SerializeField][Min(1)] private int _memoryStep = 1;
        [SerializeField][Min(0)] private int _memoryLimit = 15;
        [SerializeField][Min(0)] private int _memoryBaseCost = 60;
        [SerializeField][Min(0)] private int _memoryCostPerLevel = 40;

        [Header("チップ")]
        // マーケットに並べる順（コマンドコレクションのタブも同じ）。シングル購入で売るカードも、この中身から決まる
        [SerializeField] private CardPackData[] _shopPacks = new CardPackData[0];
        // 値段は CardPackData の値段 × これ（四捨五入）
        [SerializeField][Min(0f)] private float _packPriceMultiplier = 1f;

        [Header("シングル購入（コマンドを選んで1つずつ買う。チップより少し高め）")]
        [SerializeField][Min(0)] private int _singleNormalPrice = 40;
        [SerializeField][Min(0)] private int _singleRarePrice = 90;
        [SerializeField][Min(0)] private int _singleEpicPrice = 180;
        [SerializeField][Min(0)] private int _singleLimitPerCard = 3;

        // 空欄の要素も数える
        public int EpisodeCount => _episodes?.Length ?? 0;

        public int StartTokens => _startTokens;
        public int StartMaxHp => _startMaxHp;
        public int StartMaxMemory => _startMaxMemory;
        public CardData[] StartOwnedCards => _startOwnedCards ?? new CardData[0];
        public CardPackData FirstBuildPack => _firstBuildPack;
        public int FirstBuildPackCount => _firstBuildPackCount;
        // 空欄は除く
        public IReadOnlyList<CardPackData> ShopPacks =>
            (_shopPacks ?? new CardPackData[0]).Where(pack => pack != null).ToList();
        public float PackPriceMultiplier => _packPriceMultiplier;

        // 範囲外・空欄なら null
        public CampaignData GetEpisode(int episodeIndex)
        {
            if (_episodes == null || episodeIndex < 0 || episodeIndex >= _episodes.Length) return null;
            return _episodes[episodeIndex];
        }

        public bool HasEpisode(int episodeIndex)
        {
            var episode = GetEpisode(episodeIndex);
            return episode != null && episode.CreateStages().Count > 0;
        }

        public CampaignScoreRule CreateScoreRule()
        {
            return new CampaignScoreRule(
                _pointsPerToken,
                _penaltyPerBackupBoost,
                _rankMinScores,
                _bestRouteFrom,
                _normalRouteFrom);
        }

        public AutoDeckRule CreateAutoDeckRule()
        {
            return new AutoDeckRule(_autoDeckAttackCount, _autoDeckDefenseCount, _autoDeckSupportCount);
        }

        // 出る数はパックの封入数 × 個数で、確定枠を先に入れ、残りを抽選する。パックが未設定なら空
        public CardData[] OpenFirstBuild(System.Random random)
        {
            if (_firstBuildPack == null || _firstBuildPackCount <= 0) return new CardData[0];

            int total = _firstBuildPack.CardCount * _firstBuildPackCount;
            var cards = new List<CardData>(total);
            foreach (var card in _firstBuildGuaranteed ?? new CardData[0])
            {
                if (card == null || cards.Count >= total) continue;
                cards.Add(card);
            }
            cards.AddRange(_firstBuildPack.OpenCards(total - cards.Count, random));
            return cards.ToArray();
        }

        public SinglePurchaseRule CreateSinglePurchaseRule()
        {
            return new SinglePurchaseRule(
                _singleNormalPrice,
                _singleRarePrice,
                _singleEpicPrice,
                _singleLimitPerCard);
        }

        public UnitUpgradeRule CreateUnitUpgradeRule()
        {
            return new UnitUpgradeRule(
                new UpgradeStatRule(_startMaxHp, _hpStep, _hpLimit, _hpBaseCost, _hpCostPerLevel),
                new UpgradeStatRule(_startMaxMemory, _memoryStep, _memoryLimit, _memoryBaseCost, _memoryCostPerLevel));
        }

        // 閾値はランクの数だけ、E は 0、上のランクほど大きく
        private void OnValidate()
        {
            int rankCount = Enum.GetValues(typeof(CampaignRank)).Length;
            if (_rankMinScores == null || _rankMinScores.Length != rankCount)
            {
                var fixedScores = new int[rankCount];
                for (int i = 0; i < rankCount; i++)
                {
                    fixedScores[i] = _rankMinScores != null && i < _rankMinScores.Length ? _rankMinScores[i] : 0;
                }
                _rankMinScores = fixedScores;
            }
            _rankMinScores[0] = 0;
            for (int i = 1; i < rankCount; i++)
            {
                if (_rankMinScores[i] <= _rankMinScores[i - 1])
                {
                    _rankMinScores[i] = _rankMinScores[i - 1] + 1;
                }
            }
            if (_normalRouteFrom > _bestRouteFrom)
            {
                _normalRouteFrom = _bestRouteFrom;
            }
        }
    }
}
