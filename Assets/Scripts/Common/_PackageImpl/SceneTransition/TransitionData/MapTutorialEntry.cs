namespace ToriStudio.MemoryRogue.Common.PackageImpl.SceneTransition
{
    /// <summary>
    /// ストーリーの最初のチュートリアルの、どの場面でマップへ入るか（MapSceneTransitionData.Tutorial）。
    /// 進み具合はセーブにもランにも持たず、マップへの入り方で運ぶ: 途中でゲームを終えれば何も残らず、次の新しいストーリーでまた最初から。
    /// </summary>
    public enum MapTutorialEntry
    {
        // 済んでいる・チュートリアルの無いラン・再開
        None,

        // 会話のあと、見るか聞く（それまでファーストビルドは待つ）
        AskTutorial,

        // 最初からやり直す・見直すときも
        MapWalkthrough,

        // 結果は使わず、チュートリアルはここで終わる
        AfterPracticeBattle,
    }
}
