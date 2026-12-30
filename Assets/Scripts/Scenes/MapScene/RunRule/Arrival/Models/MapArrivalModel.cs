using ToriStudio.MemoryRogue.Common.Conversation;
using ToriStudio.MemoryRogue.Common.PackageImpl.SceneTransition;
using ToriStudio.MemoryRogue.Features.Battle;
using ToriStudio.MemoryRogue.Features.Cards;
using ToriStudio.MemoryRogue.Features.Run;

namespace ToriStudio.MemoryRogue.MapScene.RunRule
{
    /// <summary>
    /// マップへのこの訪問の始まり方（TutorialEntry）と、反映の結果から導く見えてから流すもの（RevealFlowState）。
    /// 反映と保存は MapArrivalUseCase が行う。着いたときに一度決まり、訪問の間は変わらない。
    /// </summary>
    public sealed class MapArrivalModel
    {
        private readonly MapSceneTransitionData _data;

        public MapTutorialEntry TutorialEntry => _data.Tutorial;

        public MapRevealFlowState RevealFlowState
        {
            get
            {
                if (TutorialEntry == MapTutorialEntry.AskTutorial) return MapRevealFlowState.OpeningThenTutorialQuestion;
                // 最後のステージは報酬が無いので、会話が無くてもエンディング / リザルトへ進む
                if (Outcome.CompletedNow) return MapRevealFlowState.ClearConversationThenEnding;
                if (ClearConversation != null && ClearConversation.HasLines) return MapRevealFlowState.ClearConversationThenReward;
                return MapRevealFlowState.None;
            }
        }

        public BattleResult BattleResult => TutorialEntry == MapTutorialEntry.AfterPracticeBattle ? null : _data.BattleResult;

        public bool CanOpenFirstBuild => TutorialEntry == MapTutorialEntry.None || TutorialEntry == MapTutorialEntry.AfterPracticeBattle;

        // 開けていなければ空
        public CardData[] FirstBuild { get; private set; } = new CardData[0];

        public StageOutcome Outcome { get; private set; } = StageOutcome.None;

        public ConversationData ClearConversation => Outcome.ClearedStage != null ? Outcome.ClearedStage.ClearConversation : null;

        // 節目（ファーストビルド・ステージの勝敗）は、反映したらすぐ保存する。
        // ファーストビルドは演出の途中で終了しても引き直しにならないように、負けはバックアップブーストを無かったことにできないように
        public bool NeedsSave => FirstBuild.Length > 0 || Outcome.Reward != null;

        public MapArrivalModel(MapSceneTransitionData data)
        {
            _data = data;
        }

        public void SetResult(CardData[] firstBuild, StageOutcome outcome)
        {
            FirstBuild = firstBuild ?? new CardData[0];
            Outcome = outcome ?? StageOutcome.None;
        }
    }
}
