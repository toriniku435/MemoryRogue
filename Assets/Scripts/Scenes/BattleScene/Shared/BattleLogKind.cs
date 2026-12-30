namespace ToriStudio.MemoryRogue.BattleScene.Shared
{
    /// <summary>
    /// バトルログの1行の種類。文章そのものは持たず、表示するときに Monitor の BattleLogFormatter が組み立てる
    /// </summary>
    public enum BattleLogKind
    {
        PlayerTurn,
        EnemyTurn,
        CardUsed,
        Damage,
        Heal,
        DamageOverTime,
        HealOverTime,
        StatusGained,
        StatusChanged,
        StatusRemoved,
        // StatusGained / StatusChanged の直後に続く、その時点の値での説明
        StatusDetail,
        Defeated,
        Stunned,
        // 捨て札へ行ったときは書かない
        CardPurged,
        CardReturned,
        DeckExhausted,
    }
}
