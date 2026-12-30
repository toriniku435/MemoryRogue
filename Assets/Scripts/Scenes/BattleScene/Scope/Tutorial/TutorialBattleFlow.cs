using System;
using ToriStudio.Tutorials;
using ToriStudio.MemoryRogue.Foundation.Logging;
using ToriStudio.MemoryRogue.Foundation.MasterData;
using ToriStudio.MemoryRogue.PackageImpl.Tutorials;
using ToriStudio.MemoryRogue.BattleScene.Match;
using ToriStudio.MemoryRogue.BattleScene.Piles;
using ToriStudio.MemoryRogue.BattleScene.Windows;

namespace ToriStudio.MemoryRogue.BattleScene.Scope
{
    /// <summary>
    /// 練習の戦闘の司令塔。戦闘の進め方は BattleFlow のまま、節目をチュートリアルの出来事に言い換えて流す。手札のカードを「HandCard:&lt;カードの ID&gt;」で指せるようにする。
    /// スキップの確認はウインドウに頼み、スキップされたら練習の戦闘を抜ける。最後まで進んだら戦闘はそのまま続く。
    /// </summary>
    public sealed class TutorialBattleFlow : BattleFlow
    {
        private readonly string _tutorialId;
        private readonly MasterDataManager _masterData;
        private readonly TutorialFacade _tutorial;
        private readonly BattleCardPilesFacade _piles;
        private readonly BattleWindowsFacade _windows;
        private readonly BattleMatchFacade _match;

        private IDisposable _handCardAnchors;
        private IDisposable _session;

        public TutorialBattleFlow(
            BattleFlowContext context,
            string tutorialId,
            MasterDataManager masterData,
            TutorialFacade tutorial)
            : base(context)
        {
            _tutorialId = tutorialId;
            _masterData = masterData;
            _tutorial = tutorial;
            _piles = context.Piles;
            _windows = context.Windows;
            _match = context.Match;
        }

        // 手札のカードを指すので、手札が作られた後（基底がここを呼ぶ時点）で
        protected override void OnInitialized()
        {
            _handCardAnchors = _tutorial.RegisterAnchorResolver("HandCard", _piles.FindCardTransform);
            var sequence = _masterData.Find<TutorialSequence>(_tutorialId);
            _session = _tutorial.Play(sequence.Steps, HandleEnded, _windows.ConfirmTutorialSkip);
        }

        // チュートリアルの「ターン開始」は、引き終えて操作できるようになったとき
        protected override void OnPlayerInputReady() => _tutorial.Raise(TutorialEventNames.PlayerTurnStarted);

        protected override void OnCardQueued() => _tutorial.Raise(TutorialEventNames.CardQueued);

        protected override void OnExecuteRequested() => _tutorial.Raise(TutorialEventNames.ExecuteRequested);

        protected override void OnEnemyTurnStarted() => _tutorial.Raise(TutorialEventNames.EnemyTurnStarted);

        protected override void OnDispose()
        {
            _session?.Dispose();
            _handCardAnchors?.Dispose();
        }

        private void HandleEnded(bool completed)
        {
            GameLog.Info($"--- 戦闘のチュートリアル{(completed ? "を終えた" : "をスキップ")} ---");
            if (completed) return;
            // 練習の戦闘を負けとして抜ける
            _match.LeaveTutorialBattle();
        }
    }
}
