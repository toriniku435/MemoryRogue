using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using ToriStudio.MemoryRogue.Common.Conversation;
using ToriStudio.MemoryRogue.Common.PackageImpl.WindowHosting;
using ToriStudio.MemoryRogue.Features.Cards;

namespace ToriStudio.MemoryRogue.MapScene.Windows
{
    /// <summary>
    /// マップのウインドウ（Windows）の窓口。MapWindowService と開くボタンの Presenter を組み立て、
    /// 外が開くもの（確認・報酬・ファーストビルド・会話）だけを中継する。ほかの窓口へつなぐのは Scope。
    /// ウインドウはランの状態を書き戻す先が要るので、組み立ては Connect で受け取ってから。
    /// </summary>
    public sealed class MapWindowsFacade : IDisposable
    {
        private readonly MapWindowsContext _context;

        private MapWindowService _windowService;
        private MapOpenButtonsPresenter _openButtons;

        // ほかの確認の途中なら、新しく尋ねない
        public bool IsConfirmOpen => _windowService.Confirm.IsOpen;

        public MapWindowsFacade(MapWindowsContext context)
        {
            _context = context;
        }

        public void Connect(MapWindowsConnections connections)
        {
            _windowService = new MapWindowService(_context, connections);
            _openButtons = new MapOpenButtonsPresenter(_context.Views, _windowService);
        }

        // 戦闘の結果を反映した後に呼ぶ
        public UniTask CreateWindowsAsync(CancellationToken token) => _windowService.CreateWindowsAsync(token);

        // ウインドウを作った後に呼ぶ
        public void Initialize() => _openButtons.Initialize();

        // ウインドウを使う側から片付ける
        public void Dispose()
        {
            _openButtons?.Dispose();
            _windowService?.Dispose();
        }

        public void ShowConfirm(ConfirmShowData data) => _windowService.Confirm.Show(data);

        public void ShowReward(StageRewardShowData data) => _windowService.ShowReward(data);

        public void ShowFirstBuild(CardData[] firstBuild) => _windowService.ShowFirstBuild(firstBuild);

        // 会話が無ければすぐ next
        public void PlayConversation(
            ConversationData conversation,
            Action next) => _windowService.PlayConversation(conversation, next);
    }
}
