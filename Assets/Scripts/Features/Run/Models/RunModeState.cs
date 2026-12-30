using ToriStudio.MemoryRogue.Features.Run.Challenge;

namespace ToriStudio.MemoryRogue.Features.Run
{
    /// <summary>
    /// ランのモード。ストーリーはエピソードのステージを順に、チャレンジは敵をランダムに組み、負けたら終わり。
    /// </summary>
    public enum RunMode
    {
        Campaign,
        Challenge,
    }

    /// <summary>
    /// 今のランがストーリーかチャレンジか、チャレンジならどれと階層数とシード（RunState の一部）。タイトルが決め、マップがルールを選ぶ。
    /// 階層数は始めたときの値を持つので、途中で ChallengeCatalog を調整しても遊んでいるランの長さは変わらない。
    /// </summary>
    public sealed class RunModeState
    {
        public RunMode Mode { get; private set; } = RunMode.Campaign;

        // ストーリーでは使わない
        public ChallengeType Challenge { get; private set; }

        // 0 なら終わりが無い（エンドレス）
        public int ChallengeLayerCount { get; private set; }

        public int ChallengeSeed { get; private set; }

        public bool IsChallenge => Mode == RunMode.Challenge;

        public void StartCampaign()
        {
            Mode = RunMode.Campaign;
            Challenge = ChallengeType.Normal;
            ChallengeLayerCount = 0;
            ChallengeSeed = 0;
        }

        public void StartChallenge(ChallengeType challenge, int layerCount, int seed)
        {
            Mode = RunMode.Challenge;
            Challenge = challenge;
            ChallengeLayerCount = layerCount < 0 ? 0 : layerCount;
            ChallengeSeed = seed;
        }
    }
}
