using R3;
using ToriStudio.MemoryRogue.Features.Cards;
using ToriStudio.MemoryRogue.BattleScene.Shared;

namespace ToriStudio.MemoryRogue.BattleScene.Monitor
{
    /// <summary>
    /// モニター（Monitor）の窓口を作るのに要るもの。BattleMonitorFacade のコンストラクタに渡す。
    /// プレビュー・バトルログ・対象待ちのカードは全体の状態で、どれも Scope の BattleModuleFactory が持ち、Monitor は読むだけ。
    /// </summary>
    public sealed class BattleMonitorContext
    {
        public CardPreviewModel Preview { get; }
        public BattleLogModel Log { get; }
        public ReadOnlyReactiveProperty<CardData> PendingCard { get; }
        public MonitorViews Views { get; }

        public BattleMonitorContext(
            CardPreviewModel preview,
            BattleLogModel log,
            ReadOnlyReactiveProperty<CardData> pendingCard,
            MonitorViews views)
        {
            Preview = preview;
            Log = log;
            PendingCard = pendingCard;
            Views = views;
        }
    }
}
