namespace ToriStudio.MemoryRogue.MapScene.Tutorial
{
    /// <summary>
    /// マップにいる間の、ストーリーの最初のチュートリアルの状態（MapTutorialModel.State）。
    /// </summary>
    public enum MapTutorialState
    {
        // 済んでいる・見ないと答えた・チュートリアルの無いラン
        None,

        // 答えるまでファーストビルドは待つ
        Asking,

        // 保存もファーストビルドもしない（途中で終えたら最初から）
        MapWalkthrough,
    }
}
