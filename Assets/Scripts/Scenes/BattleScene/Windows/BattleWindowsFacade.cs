using System;
using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using ToriStudio.MemoryRogue.Common.PackageImpl.WindowHosting;
using ToriStudio.MemoryRogue.Features.Cards;

namespace ToriStudio.MemoryRogue.BattleScene.Windows
{
    /// <summary>
    /// 戦闘のウインドウ（Windows）の窓口。BattleWindowService と開くボタンの Presenter を組み立て、
    /// 司令塔（BattleFlow）が開かせるもの（ログ、捨て札・パージの一覧、チュートリアルのスキップの確認）だけを中継する。
    /// ウインドウに見せる中身はほかのモジュールのものなので、組み立ては Connect で受け取ってから。
    /// </summary>
    public sealed class BattleWindowsFacade : IDisposable
    {
        private readonly BattleWindowsContext _context;

        private BattleWindowService _windowService;
        private BattleOpenButtonsPresenter _openButtons;

        public BattleWindowsFacade(BattleWindowsContext context)
        {
            _context = context;
        }

        public void Connect(BattleWindowsConnections connections)
        {
            _windowService = new BattleWindowService(_context, connections);
            _openButtons = new BattleOpenButtonsPresenter(_context.Views, _windowService, connections.OnLogRequested);
        }

        public UniTask CreateWindowsAsync(CancellationToken token) => _windowService.CreateWindowsAsync(token);

        // ウインドウを作った後に呼ぶ
        public void Initialize() => _openButtons.Initialize();

        // ウインドウを使う側から片付ける
        public void Dispose()
        {
            _openButtons?.Dispose();
            _windowService?.Dispose();
        }

        public void OpenLog(BattleLogShowData log) => _windowService.OpenLog(log);

        public void OpenDiscardPile(IReadOnlyList<CardData> cards) => _windowService.OpenDiscardPile(cards);

        public void OpenPurge(IReadOnlyList<CardData> cards) => _windowService.OpenPurge(cards);

        public void ConfirmTutorialSkip(
            Action onSkip,
            Action onCancel) => _windowService.ConfirmTutorialSkip(onSkip, onCancel);
    }
}
