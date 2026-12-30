using System;
using ToriStudio.SceneTransitions;
using ToriStudio.MemoryRogue.Common.Conversation;
using ToriStudio.MemoryRogue.Common.PackageImpl.LocalData;
using ToriStudio.MemoryRogue.Common.PackageImpl.SceneTransition;
using ToriStudio.MemoryRogue.Features.Battle;
using ToriStudio.MemoryRogue.Features.Cards;
using ToriStudio.MemoryRogue.Features.Run;
using ToriStudio.MemoryRogue.Features.Run.Campaign;

namespace ToriStudio.MemoryRogue.MapScene.RunRule
{
    /// <summary>
    /// マップでのラン（RunRule）の窓口。モードのルール、着いたときの反映、ランの状態の書き換え、マップから出ていくことを組み立て、
    /// 外が要る問い合わせと操作だけを中継する。ほかの窓口は知らず、つなぐのは Scope。
    /// ルールと着いたときの状況は作るときに決まり（ほかの窓口が読む）、ユースケースはほかのモジュールとのやりとりを Connect で受け取ってから作る。
    /// 着いたときの反映（Arrive）が何より先: 画面はその後の値で作る。
    /// </summary>
    public sealed class MapRunRuleFacade
    {
        private readonly MapRunRuleContext _context;
        private readonly RunRuleModel _rule;
        private readonly MapArrivalModel _arrival;

        private MapRunUseCase _runUseCase;
        private MapArrivalUseCase _arrivalUseCase;
        private MapStageTransitionUseCase _transitionUseCase;

        // 戦闘のシーンで呼ばれるので static
        public static Func<BattleResult, SceneTransitionData> ReturnFromPracticeBattle => MapStageTransitionUseCase.ReturnFromPracticeBattle;

        public bool StartsMapWalkthrough => _arrival.TutorialEntry == MapTutorialEntry.MapWalkthrough;

        // 見えてから流すもの（どれか1つ、または無し）。Arrive の後に決まり、訪問の間は変わらない
        public bool PlaysOpeningThenTutorialQuestion => _arrival.RevealFlowState == MapRevealFlowState.OpeningThenTutorialQuestion;

        public bool PlaysClearConversationThenEnding => _arrival.RevealFlowState == MapRevealFlowState.ClearConversationThenEnding;

        public bool PlaysClearConversationThenReward => _arrival.RevealFlowState == MapRevealFlowState.ClearConversationThenReward;

        // 開けていなければ空
        public CardData[] FirstBuild => _arrival.FirstBuild;

        public ConversationData ClearConversation => _arrival.ClearConversation;

        // 勝って進んできたときだけ、移動の演出の元の部屋
        public int? ArrivedFromIndex => _arrival.Outcome.ArrivedFromIndex;

        // 反映は済んでいる。戦闘から戻ってきたのでなければ null
        public StageReward Reward => _arrival.Outcome.Reward;

        public bool HasStory => _rule.HasStory;

        public ConversationData OpeningConversation => _rule.OpeningConversation;

        // 終わりの無いチャレンジは null
        public int? StageCount => _rule.StageCount;

        // 全部踏破した後は null
        public StagePlan CurrentStage => _rule.GetStage(_context.LocalData.Run().Progress.CurrentStageIndex);

        public MapRunRuleFacade(MapRunRuleContext context)
        {
            _context = context;
            // ランの状態はタイトルで決まっていて、マップの中では変わらない
            _rule = RunRuleFactory.Create(context.LocalData.Run(), context.Balance, context.EndlessBalance);
            _arrival = new MapArrivalModel(context.Data);
        }

        public void Connect(MapRunRuleConnections connections)
        {
            var stateUseCase = new RunStateUseCase(_context.LocalData.Run(), _context.Balance, _rule, new Random());
            _runUseCase = new MapRunUseCase(
                _context.LocalData,
                _rule,
                stateUseCase,
                connections.IsInMapWalkthrough);
            _arrivalUseCase = new MapArrivalUseCase(_arrival, _runUseCase);
            _transitionUseCase = new MapStageTransitionUseCase(
                _context.LocalData,
                _context.SceneNavigator,
                _rule,
                stateUseCase,
                _runUseCase);
        }

        public string LayerText(int stageIndex) => _rule.LayerText(stageIndex);

        public bool IsCompleted(int stageIndex) => _rule.IsCompleted(stageIndex);

        public void Arrive() => _arrivalUseCase.Arrive();

        // チュートリアルを見ないことにしたとき。開けたカードを返す
        public CardData[] StartFirstBuild() => _arrivalUseCase.StartFirstBuild();

        public void ApplyUnitUpgrade(
            int tokens,
            int maxHp,
            int maxMemory) => _runUseCase.ApplyUnitUpgrade(tokens, maxHp, maxMemory);

        public void ApplyDeckSaved(
            CardData[][] decks,
            int activeIndex) => _runUseCase.ApplyDeckSaved(decks, activeIndex);

        public void ApplyShopPurchase(
            CardData[] purchased,
            CardData[] singles,
            int remainingTokens) => _runUseCase.ApplyShopPurchase(purchased, singles, remainingTokens);

        public void SaveIfAllowed() => _runUseCase.SaveIfAllowed();

        public void StartStage() => _transitionUseCase.StartStage();

        public void CompleteCampaign() => _transitionUseCase.CompleteCampaign();

        public void LoadEnding(CampaignResult result) => _transitionUseCase.LoadEnding(result);

        public void Suspend() => _transitionUseCase.Suspend();
    }
}
