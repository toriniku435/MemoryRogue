using ToriStudio.Framework2D.VContainer;
using ToriStudio.LocalData;
using ToriStudio.MemoryRogue.Features.Run;
using ToriStudio.MemoryRogue.Foundation.AssetLoading;
using ToriStudio.MemoryRogue.Foundation.Views;

namespace ToriStudio.MemoryRogue.MapScene.Windows
{
    /// <summary>
    /// マップのウインドウ（Windows）の窓口を作るのに要る、ほかのモジュールに頼らないもの。MapWindowsFacade のコンストラクタに渡す。
    /// ランの状態の書き戻しと中断（持っているのは RunRule）は MapWindowsConnections で、Connect のときに受け取る。
    /// </summary>
    public sealed class MapWindowsContext
    {
        public IWindowHost WindowHost { get; }
        public MapWindowViews Views { get; }
        // ショップの購入とユニット強化で減った分を数え下げる
        public TokenCounterView TokenCounter { get; }
        public LocalDataFacade LocalData { get; }
        public RunBalance Balance { get; }
        public AssetLoader AssetLoader { get; }

        public MapWindowsContext(
            IWindowHost windowHost,
            MapWindowViews views,
            TokenCounterView tokenCounter,
            LocalDataFacade localData,
            RunBalance balance,
            AssetLoader assetLoader)
        {
            WindowHost = windowHost;
            Views = views;
            TokenCounter = tokenCounter;
            LocalData = localData;
            Balance = balance;
            AssetLoader = assetLoader;
        }
    }
}
