using System.Collections.Generic;
using UnityEngine;
using ToriStudio.MemoryRogue.Foundation.Conversation;
using ToriStudio.MemoryRogue.Foundation.GameData;

namespace ToriStudio.MemoryRogue.Features.Run.Campaign
{
    /// <summary>
    /// エピソード1本分のステージの並びと、始めたときの会話。マップのマス数はこのステージ数で決まり、
    /// コード側に固定の段数は無い。
    /// </summary>
    [CreateAssetMenu(fileName = "NewCampaignData", menuName = "Campaign/CampaignData")]
    [DataCategory("エピソード", 50)]
    public class CampaignData : GameDataAsset
    {
        [SerializeField] private StageData[] _stages;

        [Header("エピソードを始めてマップに着いた直後に流す会話（チュートリアルの確認の前）。空欄なら流さない")]
        [SerializeField] private ConversationData _openingConversation;

        // 無ければ null
        public ConversationData OpeningConversation => _openingConversation;

        // 呼び出し側が null チェック無しで使えるよう、空欄の要素は落とす
        public IReadOnlyList<StageData> CreateStages()
        {
            var stages = new List<StageData>();
            if (_stages == null) return stages;

            foreach (var stage in _stages)
            {
                if (stage != null)
                {
                    stages.Add(stage);
                }
            }

            return stages;
        }
    }
}
