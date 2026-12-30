using ToriStudio.MemoryRogue.Common.Conversation;
using ToriStudio.MemoryRogue.Common.PackageImpl.SoundPlayback;
using ToriStudio.MemoryRogue.Features.Units;

namespace ToriStudio.MemoryRogue.Features.Run
{
    /// <summary>
    /// マップの1マス分の中身（敵、強さ、勝敗の報酬、会話、BGM）。ストーリーは StageData から、チャレンジは EndlessBalance が組む。
    /// マップはこの形だけを見るので、ステージがアセットか乱数かを知らない。
    /// </summary>
    public sealed class StagePlan
    {
        private readonly StageReward _victoryReward;
        private readonly StageReward _defeatReward;

        // null は含まない
        public EnemyData[] Enemies { get; }

        public EnemyStrength Strength { get; }

        // 無ければ null
        public ConversationData ClearConversation { get; }

        public BgmId Bgm { get; }

        public StagePlan(
            EnemyData[] enemies,
            EnemyStrength strength,
            StageReward victoryReward,
            StageReward defeatReward,
            ConversationData clearConversation = null,
            BgmId bgm = BgmId.Battle)
        {
            Enemies = enemies ?? new EnemyData[0];
            Strength = strength ?? EnemyStrength.None;
            _victoryReward = victoryReward ?? new StageReward(true, 0, null);
            _defeatReward = defeatReward ?? new StageReward(false, 0, null);
            ClearConversation = clearConversation;
            Bgm = bgm;
        }

        public StageReward CreateReward(bool isVictory)
        {
            return isVictory ? _victoryReward : _defeatReward;
        }
    }
}
