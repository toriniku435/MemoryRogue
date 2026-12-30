using System.Collections.Generic;
using ToriStudio.MemoryRogue.Features.Run;
using ToriStudio.MemoryRogue.Foundation.Conversation;

namespace ToriStudio.MemoryRogue.Features.Run.Campaign
{
    /// <summary>
    /// ストーリー: エピソードのステージ（アセット）を順に踏破する
    /// </summary>
    public sealed class CampaignRunRuleModel : RunRuleModel
    {
        private readonly IReadOnlyList<StageData> _stages;
        private readonly ConversationData _openingConversation;

        public override int? StageCount => _stages.Count;

        public override bool HasStory => true;

        public override ConversationData OpeningConversation => _openingConversation;

        public CampaignRunRuleModel(IReadOnlyList<StageData> stages, ConversationData openingConversation)
        {
            _stages = stages ?? new StageData[0];
            _openingConversation = openingConversation;
        }

        public override StagePlan GetStage(int stageIndex)
        {
            if (stageIndex < 0 || stageIndex >= _stages.Count) return null;
            return _stages[stageIndex].CreatePlan();
        }
    }
}
