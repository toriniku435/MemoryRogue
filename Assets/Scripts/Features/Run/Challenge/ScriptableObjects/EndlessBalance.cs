using System;
using System.Collections.Generic;
using UnityEngine;
using ToriStudio.MemoryRogue.Features.CardPacks;
using ToriStudio.MemoryRogue.Features.Cards;
using ToriStudio.MemoryRogue.Features.Units;
using ToriStudio.MemoryRogue.Foundation.GameData;

namespace ToriStudio.MemoryRogue.Features.Run.Challenge
{
    /// <summary>
    /// チャレンジ（エンドレスを含む）のゲームバランス。敵の候補、深くなるほど強くなる量、勝利の報酬を持つ。
    /// 各階層は「シード + 階層」から毎回同じものを組むので（CreateStage）、保存するのはシードだけでよい。
    /// 開始時の持ち物・ユニット強化・ショップはストーリーの RunBalance を使う。
    /// </summary>
    [CreateAssetMenu(fileName = "EndlessBalance", menuName = "Campaign/EndlessBalance")]
    [DataCategory("バランス", 80)]
    public sealed class EndlessBalance : GameDataAsset
    {
        [Serializable]
        /// <summary>敵の候補1つと、出始める階層・単独で出てよいか。</summary>
        public sealed class EnemyEntry
        {
            [SerializeField] private EnemyData _enemy;
            // 1始まり
            [SerializeField][Min(1)] private int _fromLayer = 1;
            // 味方を回復する敵のように、単独では役目の無い敵は外す
            [SerializeField] private bool _canAppearAlone = true;

            public EnemyData Enemy => _enemy;
            public int FromLayer => _fromLayer;
            public bool CanAppearAlone => _canAppearAlone;
        }

        [Header("敵の候補（各階層で、ここから乱数で選ぶ）")]
        [SerializeField] private EnemyEntry[] _enemies = new EnemyEntry[0];
        // 戦闘画面に並べられるのは2体まで
        [SerializeField][Min(1)] private int _twoEnemiesFromLayer = 10;
        [SerializeField][Range(0, 100)] private int _twoEnemiesChancePercent = 60;

        [Header("強さの上乗せ（この階層数ごとに1段上がる）")]
        [SerializeField][Min(1)] private int _layersPerTier = 10;
        [SerializeField][Min(0)] private int _hpPercentPerTier = 25;
        [SerializeField][Min(0)] private int _attackBonusPerTier = 2;

        [Header("勝利報酬（トークン = 基礎 + 階層ごとの増分 × (階層 - 1)。負けたらリザルトなので支援は無い）")]
        [SerializeField][Min(0)] private int _victoryTokensBase = 100;
        [SerializeField][Min(0)] private int _victoryTokensPerLayer = 10;
        // 強さの段ごとに並べる（段が並びを超えたら最後のもの）。空欄なら報酬のカードは無し
        [SerializeField] private CardPackData[] _rewardPacksByTier = new CardPackData[0];

        public int TierOf(int stageIndex)
        {
            return Mathf.Max(0, stageIndex) / Mathf.Max(1, _layersPerTier);
        }

        // とても深い階層でもあふれないよう、long で計算して int の上限で止める
        public EnemyStrength CreateStrength(int stageIndex)
        {
            long tier = TierOf(stageIndex);
            return new EnemyStrength(
                ClampToInt(100L + tier * _hpPercentPerTier),
                ClampToInt(tier * _attackBonusPerTier));
        }

        public int VictoryTokensOf(int stageIndex)
        {
            return ClampToInt(_victoryTokensBase + (long)_victoryTokensPerLayer * Mathf.Max(0, stageIndex));
        }

        // 同じシードと階層なら、いつ呼んでも同じものになる。候補の敵がいなければ、すぐ勝つステージになる
        public StagePlan CreateStage(int seed, int stageIndex)
        {
            var random = new System.Random(MixSeed(seed, stageIndex));
            // 進行は int の上限の1つ手前で止まるので、+1 してもあふれない
            int layer = stageIndex < int.MaxValue ? stageIndex + 1 : stageIndex;

            int count = layer >= _twoEnemiesFromLayer && random.Next(100) < _twoEnemiesChancePercent ? 2 : 1;
            // 1体なら単独で出てよい敵から選ぶ
            var candidates = CandidatesFor(layer, aloneOnly: count == 1);
            var enemies = new List<EnemyData>(count);
            for (int i = 0; i < count && candidates.Count > 0; i++)
            {
                enemies.Add(candidates[random.Next(candidates.Count)]);
            }

            var pack = RewardPackFor(stageIndex);
            var drawn = pack != null ? pack.OpenCards(1, random) : new CardData[0];
            var victory = new StageReward(true, VictoryTokensOf(stageIndex), drawn.Length > 0 ? drawn[0] : null);

            return new StagePlan(
                enemies.ToArray(),
                CreateStrength(stageIndex),
                victory,
                new StageReward(false, 0, null));
        }

        private int ClampToInt(long value)
        {
            if (value > int.MaxValue) return int.MaxValue;
            return value < 0 ? 0 : (int)value;
        }

        // 条件に合うものが無ければ（設定の漏れ）、候補の全員から選ぶ
        private List<EnemyData> CandidatesFor(int layer, bool aloneOnly)
        {
            var all = new List<EnemyData>();
            var available = new List<EnemyData>();
            foreach (var entry in _enemies ?? new EnemyEntry[0])
            {
                if (entry == null || entry.Enemy == null) continue;
                all.Add(entry.Enemy);
                if (entry.FromLayer <= layer && (!aloneOnly || entry.CanAppearAlone))
                {
                    available.Add(entry.Enemy);
                }
            }
            return available.Count > 0 ? available : all;
        }

        private CardPackData RewardPackFor(int stageIndex)
        {
            if (_rewardPacksByTier == null || _rewardPacksByTier.Length == 0) return null;
            return _rewardPacksByTier[Mathf.Min(TierOf(stageIndex), _rewardPacksByTier.Length - 1)];
        }

        // 隣り合う階層で似た並びにならないよう、シードと階層を混ぜる
        private int MixSeed(int seed, int stageIndex)
        {
            unchecked
            {
                uint h = (uint)seed * 2654435761u;
                h ^= (uint)stageIndex * 2246822519u;
                h ^= h >> 15;
                h *= 3266489917u;
                h ^= h >> 13;
                return (int)h;
            }
        }
    }
}
