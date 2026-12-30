namespace ToriStudio.MemoryRogue.MapScene.RunRule
{
    /// <summary>
    /// マップが見えてから流すもの。MapSceneEntry.OnRevealed がこれで分ける。
    /// 会話が空なら、会話のウインドウはすぐ次を呼ぶ。
    /// </summary>
    public enum MapRevealFlowState
    {
        // 報酬があれば MapPresenter がそのまま開く
        None,

        OpeningThenTutorialQuestion,

        // 最後のステージは報酬が無い
        ClearConversationThenEnding,

        // 報酬ウインドウは会話を読み終えるまで待つ
        ClearConversationThenReward,
    }
}
