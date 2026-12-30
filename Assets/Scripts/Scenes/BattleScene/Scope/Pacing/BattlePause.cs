namespace ToriStudio.MemoryRogue.BattleScene.Scope
{
    /// <summary>
    /// 戦闘の流れのどこで間を置くか。長さは BattlePacer と戦闘速度の設定が決め、どこで待つかは司令塔（Scope の BattleFlow）が決める。
    /// </summary>
    public enum BattlePause
    {
        PlayerCard,
        PlayerTurnEnd,
        TurnSwitch,
        EnemySwitch,
        EnemyAction,
        EnemyTurnEnd,
        BattleEnd,
    }
}
