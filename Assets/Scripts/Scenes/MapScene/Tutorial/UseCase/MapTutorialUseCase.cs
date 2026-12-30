using System;
using ToriStudio.Framework2D.VContainer;
using ToriStudio.LocalData;
using ToriStudio.SceneTransitions;
using ToriStudio.Tutorials;
using ToriStudio.MemoryRogue.Common.Localization;
using ToriStudio.MemoryRogue.Common.Logging;
using ToriStudio.MemoryRogue.Common.PackageImpl.LocalData;
using ToriStudio.MemoryRogue.Common.PackageImpl.SceneTransition;
using ToriStudio.MemoryRogue.Common.PackageImpl.WindowHosting;
using ToriStudio.MemoryRogue.Features.Battle;

namespace ToriStudio.MemoryRogue.MapScene.Tutorial
{
    /// <summary>
    /// マップでのチュートリアルの流れ: 見るかの確認、マップの説明、練習の戦闘への送り出し、見直し、スキップの確認。
    /// 「見ますか？」を開くのは TutorialPromptPresenter。見ないと答えたら OnSkipped で知らせ、ファーストビルドへ進めるのは窓口の外。
    /// </summary>
    public sealed class MapTutorialUseCase : IDisposable
    {
        private readonly LocalDataFacade _localData;
        private readonly ISceneNavigator _sceneNavigator;
        private readonly CampaignTutorialData _tutorial;
        private readonly TutorialFacade _tutorialFacade;
        private readonly MapTutorialModel _tutorialModel;
        private readonly Action<ConfirmShowData> _showConfirm;
        private readonly Func<bool> _isConfirmOpen;
        private readonly Func<BattleResult, SceneTransitionData> _returnFromPracticeBattle;
        private IDisposable _session;

        // 答えは HandleAnswered に返ってくる
        public event Action OnPromptRequested;

        public event Action OnSkipped;

        public MapTutorialUseCase(
            MapTutorialContext context,
            MapTutorialConnections connections,
            MapTutorialModel tutorialModel)
        {
            _localData = context.LocalData;
            _sceneNavigator = context.SceneNavigator;
            _tutorial = context.Tutorial;
            _tutorialFacade = context.TutorialFacade;
            _tutorialModel = tutorialModel;
            _showConfirm = connections.ShowConfirm;
            _isConfirmOpen = connections.IsConfirmOpen;
            _returnFromPracticeBattle = connections.ReturnFromPracticeBattle;
        }

        public void PlayMapSequence()
        {
            _session = _tutorialFacade.Play(
                _tutorial != null && _tutorial.MapSequence != null ? _tutorial.MapSequence.Steps : null,
                HandleMapSequenceEnded,
                ConfirmSkip);
        }

        // 一度でも見ていれば聞かずに「見ない」と同じ流れへ
        public void AskOrSkip()
        {
            if (_localData.Settings().HasSeenTutorial)
            {
                GameLog.Info("--- チュートリアルは見たことがあるので、確認を飛ばす ---");
                HandleAnswered(false);
                return;
            }
            OnPromptRequested?.Invoke();
        }

        // 見るならファーストビルドは練習の戦闘の後
        public void HandleAnswered(bool watch)
        {
            GameLog.Info($"--- チュートリアル{(watch ? "を見る" : "は見ない")} ---");

            if (!watch)
            {
                _tutorialModel.Decline();
                OnSkipped?.Invoke();
                return;
            }
            MarkSeen();
            _tutorialModel.StartMapWalkthrough();
            PlayMapSequence();
        }

        // キャンペーンの状態は変えない（練習の戦闘の結果も使わない）
        public void Replay()
        {
            _showConfirm.Invoke(new ConfirmShowData(
                LocalizationHelper.GetUiText(UiTextKey.TutorialReplayConfirm), null,
                LocalizationHelper.GetUiText(UiTextKey.TutorialReplayOk), LocalizationHelper.GetUiText(UiTextKey.Back),
                () =>
                {
                    MarkSeen();
                    _sceneNavigator.LoadScene(new MapSceneTransitionData(tutorial: MapTutorialEntry.MapWalkthrough));
                }));
        }

        public void Dispose()
        {
            _session?.Dispose();
            _session = null;
        }

        private void MarkSeen()
        {
            if (_localData.Settings().HasSeenTutorial) return;
            _localData.Settings().SetHasSeenTutorial(true);
            _localData.SaveSettings();
        }

        // ほかの確認の途中なら尋ねず、スキップしなかったことにする
        private void ConfirmSkip(Action onSkip, Action onCancel)
        {
            if (_isConfirmOpen.Invoke())
            {
                onCancel.Invoke();
                return;
            }
            _showConfirm.Invoke(new ConfirmShowData(
                LocalizationHelper.GetUiText(UiTextKey.TutorialSkipConfirm),
                null,
                LocalizationHelper.GetUiText(UiTextKey.TutorialSkipOk),
                LocalizationHelper.GetUiText(UiTextKey.Back),
                onSkip,
                onCancel));
        }

        // スキップしたら、いつもの始まり方（ファーストビルドなど）をさせるためにマップを開き直す
        private void HandleMapSequenceEnded(bool completed)
        {
            if (!completed || _tutorial == null)
            {
                _sceneNavigator.LoadScene(new MapSceneTransitionData());
                return;
            }

            // 手順に合わせた並びのまま引かせる（切らない）
            var parameter = new BattleSceneTransitionData(
                _tutorial.CreatePlayerStatus(),
                _tutorial.Deck,
                _tutorial.Enemies,
                _returnFromPracticeBattle,
                tutorial: _tutorial.BattleSequence,
                shuffleDeck: false);
            _sceneNavigator.LoadScene(parameter);
        }
    }
}
