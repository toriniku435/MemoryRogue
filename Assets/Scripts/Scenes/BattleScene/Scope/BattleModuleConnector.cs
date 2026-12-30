using System;
using ToriStudio.MemoryRogue.Common.PackageImpl.WindowHosting;
using ToriStudio.MemoryRogue.BattleScene.Match;
using ToriStudio.MemoryRogue.BattleScene.Monitor;
using ToriStudio.MemoryRogue.BattleScene.Piles;
using ToriStudio.MemoryRogue.BattleScene.Units;
using ToriStudio.MemoryRogue.BattleScene.Windows;

namespace ToriStudio.MemoryRogue.BattleScene.Scope
{
    /// <summary>
    /// 司令塔 BattleFlow に頼まれて、モジュールの窓口に Connections を渡す: どの知らせが誰へ行き、何を命じるかの一覧。
    /// 向け先のやりとりは BattleTargetingFlow が自分で決め、ここは受け取って渡すだけ。ターンの進め方は持たない。
    /// </summary>
    public sealed class BattleModuleConnector
    {
        private readonly BattleMatchFacade _match;
        private readonly BattleUnitsFacade _units;
        private readonly BattleCardPilesFacade _piles;
        private readonly BattleMonitorFacade _monitor;
        private readonly BattleWindowsFacade _windows;
        private readonly BattleTargetingFlow _targeting;
        private readonly BattleLogRecorder _logRecorder;

        public BattleModuleConnector(
            BattleMatchFacade match,
            BattleUnitsFacade units,
            BattleCardPilesFacade piles,
            BattleMonitorFacade monitor,
            BattleWindowsFacade windows,
            BattleTargetingFlow targeting,
            BattleLogRecorder logRecorder)
        {
            _match = match;
            _units = units;
            _piles = piles;
            _monitor = monitor;
            _windows = windows;
            _targeting = targeting;
            _logRecorder = logRecorder;
        }

        // 窓口の Initialize より前に呼ぶ。どの窓口の Connect も作るだけで相手を呼ばないので、呼ぶ順は問わない。
        // 積まれた知らせは司令塔へ
        public void Connect(Action onCardQueued)
        {
            _units.Connect(_targeting.CreateUnitsConnections());
            _piles.Connect(new BattleCardPilesConnections(
                targeting: _targeting.CreatePilesAccess(),
                listeners: new BattleCardPilesListeners(
                    onCardDisposed: _logRecorder.RecordCardDisposed,
                    onCardQueued: onCardQueued,
                    onDiscardPileClicked: _windows.OpenDiscardPile,
                    onPurgeClicked: _windows.OpenPurge)));
            // あきらめるは、決着の後は画面に触れないが、来ても対戦の側が何もしない
            _windows.Connect(new BattleWindowsConnections(
                onSurrenderRequested: _match.Surrender,
                onLogRequested: OpenLog));
        }

        // ログはウインドウを開いている間も増えるので、写しではなく読み口を渡す
        private void OpenLog()
        {
            _windows.OpenLog(new BattleLogShowData(() => _monitor.LogCount, _monitor.LogLineAt, _monitor.LogAdded));
        }
    }
}
