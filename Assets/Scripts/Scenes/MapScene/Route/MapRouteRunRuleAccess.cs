using System;
using ToriStudio.MemoryRogue.Features.Run;

namespace ToriStudio.MemoryRogue.MapScene.Route
{
    /// <summary>
    /// マップの経路（Route）がラン（RunRule）に聞くことと頼むこと。ルールと着いたときの状況、ステージ開始。
    /// 中身を埋めるのは Scope の MapModuleWiring。
    /// </summary>
    public sealed class MapRouteRunRuleAccess
    {
        // 終わりの無いチャレンジは null
        public int? StageCount { get; }
        public Func<int, string> LayerText { get; }
        public Func<int, bool> IsCompleted { get; }
        public Func<int?> ArrivedFromIndex { get; }
        public Func<StageReward> Reward { get; }
        // true なら、会話を読み終えてから ShowReward が呼ばれる
        public Func<bool> HoldsRewardForConversation { get; }
        public Action StartStage { get; }

        public MapRouteRunRuleAccess(
            int? stageCount,
            Func<int, string> layerText,
            Func<int, bool> isCompleted,
            Func<int?> arrivedFromIndex,
            Func<StageReward> reward,
            Func<bool> holdsRewardForConversation,
            Action startStage)
        {
            StageCount = stageCount;
            LayerText = layerText;
            IsCompleted = isCompleted;
            ArrivedFromIndex = arrivedFromIndex;
            Reward = reward;
            HoldsRewardForConversation = holdsRewardForConversation;
            StartStage = startStage;
        }
    }
}
