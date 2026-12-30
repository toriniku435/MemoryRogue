using System.Collections.Generic;
using UnityEngine;
using ToriStudio.MemoryRogue.Common.Conversation;
using ToriStudio.MemoryRogue.Common.GameData;
using ToriStudio.MemoryRogue.Common.PackageImpl.SoundPlayback;
using ToriStudio.MemoryRogue.Features.Cards;
using ToriStudio.MemoryRogue.Features.Units;

namespace ToriStudio.MemoryRogue.Features.Run
{
    /// <summary>
    /// ストーリーの1ステージ分。敵、強さの上乗せ、勝敗ごとの報酬、BGM、勝った後の会話を持ち、マップへは StagePlan にして渡す。
    /// </summary>
    [CreateAssetMenu(fileName = "NewStageData", menuName = "Campaign/StageData")]
    [DataCategory("ステージ", 40)]
    public class StageData : GameDataAsset
    {
        [SerializeField] private string _id;

        // この並びが敵の行動順になる
        [SerializeField] private EnemyData[] _enemies;

        [Header("勝利報酬（トークンとカード1枚）")]
        [SerializeField][Min(0)] private int _victoryTokens;
        [SerializeField] private CardData _victoryCard;

        [Header("敗北時の支援（トークンのみ。勝利時の2倍程度が目安）")]
        [SerializeField][Min(0)] private int _defeatTokens;

        [Header("敵の強さの上乗せ（ストーリー後半を少し強くする。100% / 0 で上乗せ無し）")]
        [SerializeField][Min(1)] private int _enemyHpPercent = 100;
        [SerializeField][Min(0)] private int _enemyAttackBonus;

        [Header("勝ってマップに戻った直後に流す会話（報酬の前）。空欄なら流さない")]
        [SerializeField] private ConversationData _clearConversation;

        [Header("戦闘中に流す BGM（ボス戦なら BossBattle）")]
        [SerializeField] private BgmId _bgm = BgmId.Battle;

        public string Id => _id;

        // 無ければ null
        public ConversationData ClearConversation => _clearConversation;

        // 100% / 0 なら EnemyStrength.None
        public EnemyStrength Strength => _enemyHpPercent == 100 && _enemyAttackBonus == 0
            ? EnemyStrength.None
            : new EnemyStrength(_enemyHpPercent, _enemyAttackBonus);

        // 勝てばトークンとカード、負ければ支援のトークンだけ。カードが空欄なら勝っても付かない
        public StageReward CreateReward(bool isVictory)
        {
            return isVictory
                ? new StageReward(true, _victoryTokens, _victoryCard)
                : new StageReward(false, _defeatTokens, null);
        }

        public StagePlan CreatePlan()
        {
            return new StagePlan(
                CreateEnemyLineup(),
                Strength,
                CreateReward(true),
                CreateReward(false),
                _clearConversation,
                _bgm);
        }

        // 呼び出し側が null チェック無しで使えるよう、空欄の要素は落とす
        public EnemyData[] CreateEnemyLineup()
        {
            if (_enemies == null) return new EnemyData[0];

            var lineup = new List<EnemyData>(_enemies.Length);
            foreach (var enemy in _enemies)
            {
                if (enemy != null)
                {
                    lineup.Add(enemy);
                }
            }

            return lineup.ToArray();
        }
    }
}
