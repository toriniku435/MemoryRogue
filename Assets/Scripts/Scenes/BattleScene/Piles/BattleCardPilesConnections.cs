namespace ToriStudio.MemoryRogue.BattleScene.Piles
{
    /// <summary>
    /// カードの置き場（Piles）がほかから受け取るもの。相手の司令塔ごとの束（向け先は BattleTargetingFlow、ターンは BattleFlow）で持つ。
    /// 向け先の束は BattleTargetingFlow が作り、Scope の BattleModuleConnector が知らせの束と合わせて BattleCardPilesFacade.Connect に渡す。
    /// </summary>
    public sealed class BattleCardPilesConnections
    {
        public BattleCardPilesTargetingAccess Targeting { get; }
        public BattleCardPilesListeners Listeners { get; }

        public BattleCardPilesConnections(BattleCardPilesTargetingAccess targeting, BattleCardPilesListeners listeners)
        {
            Targeting = targeting;
            Listeners = listeners;
        }
    }
}
