using UnityEngine;
using ToriStudio.WindowHosting;
using ToriStudio.MemoryRogue.Common.PackageImpl.WindowHosting;
using ToriStudio.MemoryRogue.Window.BattleLog.Presenters;
using ToriStudio.MemoryRogue.Window.BattleLog.Views;

namespace ToriStudio.MemoryRogue.Window.BattleLog.Initializer
{
    /// <summary>
    /// 戦闘全体のログのウインドウ（BattleLogWindow.prefab）のコンポジションルート。Presenter を作るだけ。
    /// </summary>
    public sealed class BattleLogWindowInitializer : WindowInitializerBase<BattleLogInitData, BattleLogWindowPresenter>
    {
        [SerializeField] private BattleLogWindowView _view;

        protected override BattleLogWindowPresenter Initialize(BattleLogInitData data)
        {
            return new BattleLogWindowPresenter(_view);
        }
    }
}
