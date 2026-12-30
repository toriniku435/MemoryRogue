namespace ToriStudio.MemoryRogue.Editor.RunSimulation
{
    /// <summary>
    /// 自動で遊ぶときの、トークンの使い方。
    /// </summary>
    public enum RunSpendingPolicy
    {
        None,

        // 安い段から上げ、上げきってからチップを買う
        UpgradeFirst,

        // チップだけを買う（強化はしない）
        PacksOnly,

        // 強化1段とチップ1つを交互に。次の番のものが買えるまで貯める
        Alternate,
    }
}
