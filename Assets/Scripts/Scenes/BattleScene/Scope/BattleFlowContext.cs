using ToriStudio.LocalData;
using ToriStudio.MemoryRogue.Features.Battle;
using ToriStudio.MemoryRogue.Foundation.Interaction;
using ToriStudio.MemoryRogue.BattleScene.Match;
using ToriStudio.MemoryRogue.BattleScene.Monitor;
using ToriStudio.MemoryRogue.BattleScene.Piles;
using ToriStudio.MemoryRogue.BattleScene.Shared;
using ToriStudio.MemoryRogue.BattleScene.Units;
using ToriStudio.MemoryRogue.BattleScene.Windows;

namespace ToriStudio.MemoryRogue.BattleScene.Scope
{
    /// <summary>
    /// 司令塔 BattleFlow が使うもの一式。BattleFlow を継承する特別な戦闘（TutorialBattleFlow など）も、これをそのまま基底へ渡す。
    /// 作るのは BattleModuleFactory。
    /// </summary>
    public sealed class BattleFlowContext
    {
        public BattleProgress Progress { get; }
        public BattleMatchFacade Match { get; }
        public BattleUnitsFacade Units { get; }
        public BattleCardPilesFacade Piles { get; }
        public BattleMonitorFacade Monitor { get; }
        public BattleWindowsFacade Windows { get; }
        public BattleTargetingFlow Targeting { get; }
        public BattleLogRecorder LogRecorder { get; }
        public BattleModuleConnector Connector { get; }
        public InputLock InputLock { get; }
        public CardPreviewModel Preview { get; }
        public CurrentActionModel CurrentAction { get; }
        public InteractionMode InteractionMode { get; }
        public LocalDataFacade LocalData { get; }

        public BattleFlowContext(
            BattleProgress progress,
            BattleMatchFacade match,
            BattleUnitsFacade units,
            BattleCardPilesFacade piles,
            BattleMonitorFacade monitor,
            BattleWindowsFacade windows,
            BattleTargetingFlow targeting,
            BattleLogRecorder logRecorder,
            BattleModuleConnector connector,
            InputLock inputLock,
            CardPreviewModel preview,
            CurrentActionModel currentAction,
            InteractionMode interactionMode,
            LocalDataFacade localData)
        {
            Progress = progress;
            Match = match;
            Units = units;
            Piles = piles;
            Monitor = monitor;
            Windows = windows;
            Targeting = targeting;
            LogRecorder = logRecorder;
            Connector = connector;
            InputLock = inputLock;
            Preview = preview;
            CurrentAction = currentAction;
            InteractionMode = interactionMode;
            LocalData = localData;
        }
    }
}
