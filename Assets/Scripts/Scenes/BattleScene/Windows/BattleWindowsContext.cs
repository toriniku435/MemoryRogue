using ToriStudio.Framework2D.VContainer;

namespace ToriStudio.MemoryRogue.BattleScene.Windows
{
    /// <summary>
    /// 戦闘のウインドウ（Windows）の窓口を作るのに要る、ほかのモジュールに頼らないもの。BattleWindowsFacade のコンストラクタに渡す。
    /// ウインドウに見せる中身は BattleWindowsConnections で、Connect のときに受け取る。
    /// </summary>
    public sealed class BattleWindowsContext
    {
        public IWindowHost WindowHost { get; }
        public BattleWindowViews Views { get; }

        public BattleWindowsContext(IWindowHost windowHost, BattleWindowViews views)
        {
            WindowHost = windowHost;
            Views = views;
        }
    }
}
