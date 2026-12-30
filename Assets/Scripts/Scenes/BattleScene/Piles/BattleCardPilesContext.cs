using ToriStudio.SoundPlayback;
using ToriStudio.MemoryRogue.Features.Battle;
using ToriStudio.MemoryRogue.Features.Units;
using ToriStudio.MemoryRogue.Foundation.Interaction;
using ToriStudio.MemoryRogue.BattleScene.Shared;

namespace ToriStudio.MemoryRogue.BattleScene.Piles
{
    /// <summary>
    /// カードの置き場（Piles）の窓口を作るのに要る、ほかのモジュールに頼らないもの。BattleCardPilesFacade のコンストラクタに渡す。
    /// 置き場のモデル・ユースケースとプレイヤーは戦闘のルール（Features の BattleRules）のもので、Scope の BattleModuleFactory から受け取る。
    /// ほかのモジュールに頼むこと・知らせる先は BattleCardPilesConnections で、Connect のときに受け取る。
    /// </summary>
    public sealed class BattleCardPilesContext
    {
        public BattleCardPilesModel Piles { get; }
        public BattleCardQueueUseCase QueueUseCase { get; }
        public BattleCardExecuteUseCase ExecuteUseCase { get; }
        public UnitStatusModel Player { get; }
        public CardPreviewModel Preview { get; }
        public TargetFocusModel Focus { get; }
        public BattleCardPilesViews Views { get; }
        public InteractionMode InteractionMode { get; }
        public ISePlayer SePlayer { get; }

        public BattleCardPilesContext(
            BattleCardPilesModel piles,
            BattleCardQueueUseCase queueUseCase,
            BattleCardExecuteUseCase executeUseCase,
            UnitStatusModel player,
            CardPreviewModel preview,
            TargetFocusModel focus,
            BattleCardPilesViews views,
            InteractionMode interactionMode,
            ISePlayer sePlayer)
        {
            Piles = piles;
            QueueUseCase = queueUseCase;
            ExecuteUseCase = executeUseCase;
            Player = player;
            Preview = preview;
            Focus = focus;
            Views = views;
            InteractionMode = interactionMode;
            SePlayer = sePlayer;
        }
    }
}
