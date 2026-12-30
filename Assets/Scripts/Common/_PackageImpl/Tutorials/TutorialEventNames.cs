namespace ToriStudio.MemoryRogue.Common.PackageImpl.Tutorials
{
    /// <summary>
    /// チュートリアルの手を先へ進める、このゲームの出来事の名前。手順（TutorialStep._eventName）はこの名前で待ち、
    /// 起きた場所が TutorialFacade.Raise に投げる（投げるのは各シーンのチュートリアルのモジュールで、ゲームの本体には入れない）
    /// </summary>
    public static class TutorialEventNames
    {
        public const string CardQueued = "CardQueued";
        public const string ExecuteRequested = "ExecuteRequested";
        // 引き終わったあと
        public const string PlayerTurnStarted = "PlayerTurnStarted";
        // プレイヤーのカードを実行し終えたあと
        public const string EnemyTurnStarted = "EnemyTurnStarted";
    }
}
