using ToriStudio.SoundPlayback;
using ToriStudio.MemoryRogue.Features.Battle;
using ToriStudio.MemoryRogue.Features.Units;
using ToriStudio.MemoryRogue.Foundation.AssetLoading;
using ToriStudio.MemoryRogue.Foundation.Interaction;
using ToriStudio.MemoryRogue.BattleScene.Shared;

namespace ToriStudio.MemoryRogue.BattleScene.Units
{
    /// <summary>
    /// 戦場のユニット（Units）の窓口を作るのに要る、ほかのモジュールに頼らないもの。BattleUnitsFacade のコンストラクタに渡す。
    /// ユニットのモデルと対象の決め方は戦闘のルール（Features の BattleRules）のもの。ほかのモジュールとのやりとりは BattleUnitsConnections で、Connect のときに受け取る。
    /// </summary>
    public sealed class BattleUnitsContext
    {
        public UnitStatusModel Player { get; }
        // null ならシーンに置いた絵のまま
        public PlayerData PlayerData { get; }
        public EnemyPartyModel Enemies { get; }
        public PriorityTargetModel PriorityTarget { get; }
        public BattleTargetResolver Targets { get; }
        public UnitViews Views { get; }
        public CardPreviewModel Preview { get; }
        public TargetFocusModel Focus { get; }
        // 書くのは司令塔。Units は読むだけ
        public CurrentActionModel CurrentAction { get; }
        public InteractionMode InteractionMode { get; }
        public ISePlayer SePlayer { get; }
        public AssetLoader AssetLoader { get; }

        public BattleUnitsContext(
            UnitStatusModel player,
            PlayerData playerData,
            EnemyPartyModel enemies,
            PriorityTargetModel priorityTarget,
            BattleTargetResolver targets,
            UnitViews views,
            CardPreviewModel preview,
            TargetFocusModel focus,
            CurrentActionModel currentAction,
            InteractionMode interactionMode,
            ISePlayer sePlayer,
            AssetLoader assetLoader)
        {
            Player = player;
            PlayerData = playerData;
            Enemies = enemies;
            PriorityTarget = priorityTarget;
            Targets = targets;
            Views = views;
            Preview = preview;
            Focus = focus;
            CurrentAction = currentAction;
            InteractionMode = interactionMode;
            SePlayer = sePlayer;
            AssetLoader = assetLoader;
        }
    }
}
