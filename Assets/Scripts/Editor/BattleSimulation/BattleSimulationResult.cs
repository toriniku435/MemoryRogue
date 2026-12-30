namespace ToriStudio.MemoryRogue.Editor.BattleSimulation
{
    /// <summary>
    /// 1戦の終わり方。TimedOut は決着がつかないまま上限のターンに届いたもの。
    /// </summary>
    public enum BattleSimulationOutcome
    {
        Victory,
        Defeat,
        DeckExhausted,
        TimedOut,
    }

    /// <summary>
    /// シミュレーションした1戦の結果。
    /// </summary>
    public readonly struct BattleSimulationResult
    {
        public int Seed { get; }
        public BattleSimulationOutcome Outcome { get; }
        public int TurnCount { get; }
        public int RemainingHp { get; }
        // ランに反映するのに要る（1戦だけなら使わない）
        public int TokenBonusPercent { get; }
        public int TokensSpent { get; }

        public BattleSimulationResult(
            int seed,
            BattleSimulationOutcome outcome,
            int turnCount,
            int remainingHp,
            int tokenBonusPercent = 0,
            int tokensSpent = 0)
        {
            Seed = seed;
            Outcome = outcome;
            TurnCount = turnCount;
            RemainingHp = remainingHp;
            TokenBonusPercent = tokenBonusPercent;
            TokensSpent = tokensSpent;
        }
    }
}
