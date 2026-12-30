using System.Collections.Generic;
using ToriStudio.MemoryRogue.Features.Run;
using ToriStudio.MemoryRogue.Foundation.Conversation;

namespace ToriStudio.MemoryRogue.Features.Run.Challenge
{
    /// <summary>
    /// チャレンジ（ノーマル / ハード / マスター / エンドレス）: 各階層の敵をシードから乱数で組み、10階層ごとに強くなる。
    /// 階層数が決まっていれば（0 より大きければ）そこで踏破、0 なら負けるまで終わらない（エンドレス）
    /// </summary>
    public sealed class ChallengeRunRuleModel : RunRuleModel
    {
        private readonly EndlessBalance _balance;
        private readonly int _seed;
        private readonly int _layerCount;
        // 同じ階層は同じ中身になるので、一度組んだものは使い回す（報酬のカードの抽選をやり直さない）
        private readonly Dictionary<int, StagePlan> _cache = new Dictionary<int, StagePlan>();

        public override int? StageCount => _layerCount > 0 ? _layerCount : (int?)null;

        public override bool HasStory => false;

        public override ConversationData OpeningConversation => null;

        public ChallengeRunRuleModel(EndlessBalance balance, int seed, int layerCount)
        {
            _balance = balance;
            _seed = seed;
            _layerCount = layerCount < 0 ? 0 : layerCount;
        }

        public override StagePlan GetStage(int stageIndex)
        {
            if (stageIndex < 0 || _balance == null || IsCompleted(stageIndex)) return null;
            if (!_cache.TryGetValue(stageIndex, out var plan))
            {
                plan = _balance.CreateStage(_seed, stageIndex);
                _cache.Add(stageIndex, plan);
            }
            return plan;
        }
    }
}
