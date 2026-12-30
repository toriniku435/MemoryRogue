namespace ToriStudio.MemoryRogue.Features.Battle
{
    /// <summary>
    /// 戦闘の結果。戦闘はこれを作るだけで、どのシーンへどう持って行くかは知らない
    /// （BattleSceneTransitionData.CreateReturnData が、戻り先のシーンのデータに包む）。
    /// </summary>
    public sealed class BattleResult
    {
        public bool IsVictory { get; }

        // 勝ったときのトークンの上乗せ。増やすのは受け取る側
        public int TokenBonusPercent { get; }

        // 勝っても負けても戻らない。差し引くのは受け取る側
        public int TokensSpent { get; }

        public BattleResult(bool isVictory, int tokenBonusPercent = 0, int tokensSpent = 0)
        {
            IsVictory = isVictory;
            TokenBonusPercent = tokenBonusPercent < 0 ? 0 : tokenBonusPercent;
            TokensSpent = tokensSpent < 0 ? 0 : tokensSpent;
        }
    }
}
