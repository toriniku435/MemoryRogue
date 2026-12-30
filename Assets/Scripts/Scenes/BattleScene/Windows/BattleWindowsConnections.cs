using System;

namespace ToriStudio.MemoryRogue.BattleScene.Windows
{
    /// <summary>
    /// 戦闘のウインドウ（Windows）がほかから受け取るもの。どれも司令塔（BattleFlow）への知らせ。
    /// 「あきらめる」で対戦を終わらせるのも、ログの読み口を渡して開かせるのも司令塔。
    /// 中身は Scope の BattleModuleConnector が埋めて BattleWindowsFacade.Connect に渡す。
    /// </summary>
    public sealed class BattleWindowsConnections
    {
        public Action OnSurrenderRequested { get; }
        public Action OnLogRequested { get; }

        public BattleWindowsConnections(Action onSurrenderRequested, Action onLogRequested)
        {
            OnSurrenderRequested = onSurrenderRequested;
            OnLogRequested = onLogRequested;
        }
    }
}
