using System.Linq;
using VContainer;
using ToriStudio.Framework2D.VContainer;
using ToriStudio.LocalData;
using ToriStudio.SoundPlayback;
using ToriStudio.Tutorials;
using ToriStudio.MemoryRogue.Features.Battle;
using ToriStudio.MemoryRogue.Features.Cards;
using ToriStudio.MemoryRogue.Features.Units;
using ToriStudio.MemoryRogue.Foundation.AssetLoading;
using ToriStudio.MemoryRogue.Foundation.Interaction;
using ToriStudio.MemoryRogue.Foundation.MasterData;
using ToriStudio.MemoryRogue.PackageImpl.SceneTransition;
using ToriStudio.MemoryRogue.BattleScene.Match;
using ToriStudio.MemoryRogue.BattleScene.Monitor;
using ToriStudio.MemoryRogue.BattleScene.Piles;
using ToriStudio.MemoryRogue.BattleScene.Shared;
using ToriStudio.MemoryRogue.BattleScene.Units;
using ToriStudio.MemoryRogue.BattleScene.Windows;

namespace ToriStudio.MemoryRogue.BattleScene.Scope
{
    /// <summary>
    /// モジュールの窓口と司令塔（BattleFlow（練習の戦闘では TutorialBattleFlow）・BattleTargetingFlow・BattleLogRecorder）を、コンテナにあるものだけで作る。つなぐのは BattleFlow（BattleModuleConnector）。
    /// どれもコンストラクタでほかを呼ばないので、作る順には頼らない。
    /// 戦闘のルール（BattleRules）と、全体にかかる画面の状態（CardPreviewModel・TargetFocusModel・対象待ち・処理中のカード・バトルログ・操作の種類）もここが持ち、シーンのスコープの登録には頼らない。
    /// </summary>
    public sealed class BattleModuleFactory
    {
        private readonly BattleSceneViewHolder _views;
        private readonly IObjectResolver _resolver;
        // Piles と Units が書き、Monitor が読む。タッチでは実行が始まると司令塔（BattleFlow）が消す
        private readonly CardPreviewModel _preview = new CardPreviewModel();
        // Units（対象の候補一覧）と Piles（実行リストのカード）が書き、Units が読む
        private readonly TargetFocusModel _focus = new TargetFocusModel();
        // 司令塔の側（BattleLogRecorder）だけが書き、Monitor が読む
        private readonly BattleLogModel _log = new BattleLogModel();
        // 司令塔（BattleTargetingFlow）だけが書き、Piles・Units・Monitor が読む
        private readonly TargetChoiceModel _choice = new TargetChoiceModel();
        // 司令塔（BattleFlow）だけが書き、Units が読む
        private readonly CurrentActionModel _currentAction = new CurrentActionModel();
        private readonly InteractionMode _interactionMode = InteractionModeDetector.Current;
        // 戦闘のルール（モデルとユースケース）。窓口には要る分だけを渡す
        private readonly BattleRules _rules;

        public BattleModuleFactory(BattleSceneViewHolder views, IObjectResolver resolver)
        {
            _views = views;
            _resolver = resolver;
            _rules = CreateRules();
        }

        public BattleUnitsFacade CreateUnits()
        {
            return new BattleUnitsFacade(new BattleUnitsContext(
                _rules.Player,
                _resolver.Resolve<PlayerData>(),
                _rules.Enemies,
                _rules.PriorityTarget,
                _rules.Targets,
                _views.UnitViews,
                _preview,
                _focus,
                _currentAction,
                _interactionMode,
                _resolver.Resolve<ISePlayer>(),
                _resolver.Resolve<AssetLoader>()));
        }

        public BattleMatchFacade CreateMatch()
        {
            return new BattleMatchFacade(new BattleMatchContext(
                _resolver.Resolve<ISceneNavigator>(),
                _resolver.Resolve<BattleSceneTransitionData>().CreateReturnData));
        }

        public BattleCardPilesFacade CreatePiles()
        {
            return new BattleCardPilesFacade(new BattleCardPilesContext(
                _rules.Piles,
                _rules.QueueUseCase,
                _rules.ExecuteUseCase,
                _rules.Player,
                _preview,
                _focus,
                _views.CardPilesViews,
                _interactionMode,
                _resolver.Resolve<ISePlayer>()));
        }

        public BattleMonitorFacade CreateMonitor()
        {
            return new BattleMonitorFacade(new BattleMonitorContext(
                _preview,
                _log,
                _choice.PendingCard,
                _views.MonitorViews));
        }

        public BattleWindowsFacade CreateWindows()
        {
            return new BattleWindowsFacade(new BattleWindowsContext(
                _resolver.Resolve<IWindowHost>(),
                _views.WindowViews));
        }

        // ユニットは名前とアイコンの札にして書くので、並びはここで Units から読む
        public BattleLogRecorder CreateLogRecorder()
        {
            var units = _resolver.Resolve<BattleUnitsFacade>();
            return new BattleLogRecorder(
                _log,
                units.Player,
                units.PlayerPortrait,
                units.Enemies.Select(enemy => (enemy, units.EnemyDataOf(enemy))).ToList());
        }

        // 遷移データがチュートリアルを指すときだけ、練習の戦闘の司令塔にする
        public IBattleFlow CreateFlow()
        {
            var context = CreateFlowContext();
            string tutorialId = _resolver.Resolve<BattleSceneTransitionData>().TutorialId;
            if (string.IsNullOrEmpty(tutorialId)) return new BattleFlow(context);

            return new TutorialBattleFlow(
                context,
                tutorialId,
                _resolver.Resolve<MasterDataManager>(),
                _resolver.Resolve<TutorialFacade>());
        }

        // 対象待ちを書くのはこの司令塔だけ
        public BattleTargetingFlow CreateTargeting()
        {
            return new BattleTargetingFlow(
                _choice,
                _resolver.Resolve<BattleUnitsFacade>(),
                _resolver.Resolve<BattleCardPilesFacade>());
        }

        // カードと敵は遷移データに ID で渡ってくるので、マスターデータから引き直す
        private BattleRules CreateRules()
        {
            var data = _resolver.Resolve<BattleSceneTransitionData>();
            var masterData = _resolver.Resolve<MasterDataManager>();
            return new BattleRules(new BattleSetup(
                data.PlayerStatus,
                masterData.FindAll<CardData>(data.DeckIds),
                data.ShuffleDeck,
                data.Tokens,
                masterData.FindAll<EnemyData>(data.EnemyIds),
                data.EnemyStrength,
                _views.UnitViews.EnemyStatusViews.Count,
                new System.Random()));
        }

        private BattleFlowContext CreateFlowContext()
        {
            return new BattleFlowContext(
                new BattleProgress(_rules),
                _resolver.Resolve<BattleMatchFacade>(),
                _resolver.Resolve<BattleUnitsFacade>(),
                _resolver.Resolve<BattleCardPilesFacade>(),
                _resolver.Resolve<BattleMonitorFacade>(),
                _resolver.Resolve<BattleWindowsFacade>(),
                _resolver.Resolve<BattleTargetingFlow>(),
                _resolver.Resolve<BattleLogRecorder>(),
                new BattleModuleConnector(
                    _resolver.Resolve<BattleMatchFacade>(),
                    _resolver.Resolve<BattleUnitsFacade>(),
                    _resolver.Resolve<BattleCardPilesFacade>(),
                    _resolver.Resolve<BattleMonitorFacade>(),
                    _resolver.Resolve<BattleWindowsFacade>(),
                    _resolver.Resolve<BattleTargetingFlow>(),
                    _resolver.Resolve<BattleLogRecorder>()),
                _resolver.Resolve<InputLock>(),
                _preview,
                _currentAction,
                _interactionMode,
                _resolver.Resolve<LocalDataFacade>());
        }
    }
}
