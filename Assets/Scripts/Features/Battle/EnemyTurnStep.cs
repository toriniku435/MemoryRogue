namespace ToriStudio.MemoryRogue.Features.Battle
{
    /// <summary>
    /// 敵の番で、次に何が起きるか（BattleProgress.EnemyTurn が、それを起こす直前に1つずつ返す）。
    /// 間を置くかどうか、どれだけ置くかは、回す側が決める。
    /// </summary>
    public enum EnemyTurnStep
    {
        // 次の敵の番に移る
        NextEnemy,
        // 敵が1回行動する
        Action,
        // 敵の番の終わりの効果（ウイルスなど）が起きる
        TurnEndEffects,
    }
}
