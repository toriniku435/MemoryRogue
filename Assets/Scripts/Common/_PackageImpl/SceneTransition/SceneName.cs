namespace ToriStudio.MemoryRogue.Common.PackageImpl.SceneTransition
{
    /// <summary>
    /// シーン名。遷移元と遷移先で同じ文字列を書かずに済むよう、ここに1箇所だけ置く。
    /// 値はシーンファイル名そのままで、Build Settings の登録名と一致している必要がある。
    /// </summary>
    public static class SceneName
    {
        // フレームワークのパッケージが持つ起動のシーン。遷移で入ることはないので、遷移データもスコープも無い
        public const string Boot = "BootScene";
        public const string Title = "TitleScene";
        public const string Map = "MapScene";
        public const string Battle = "BattleScene";
        public const string Ending = "EndingScene";
        public const string Result = "ResultScene";
    }
}
