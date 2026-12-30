using R3;
using ToriStudio.Framework2D.VContainer;
using ToriStudio.MemoryRogue.Common.Localization;
using ToriStudio.MemoryRogue.Common.PackageImpl.SceneTransition;
using ToriStudio.MemoryRogue.Features.Run.Challenge;
using ToriStudio.MemoryRogue.ResultScene.Views;

namespace ToriStudio.MemoryRogue.ResultScene.Presenters
{
    /// <summary>
    /// チャレンジのリザルトを受け持つ Presenter。ストーリーと同じ演出で、内訳を突破した階層と最高記録に、
    /// ランクを到達した階層に置き換えて見せる。演出のあとは画面のタップでも「タイトルへ」でも戻る。
    /// </summary>
    public sealed class ChallengeResultPresenter : PresenterBase
    {
        private readonly ResultSceneViewHolder _viewHolder;
        private readonly ChallengeResultTransitionData _result;
        private readonly ISceneNavigator _sceneNavigator;
        private bool _isLeaving;

        public ChallengeResultPresenter(
            ResultSceneViewHolder viewHolder,
            ChallengeResultTransitionData result,
            ISceneNavigator sceneNavigator)
        {
            _viewHolder = viewHolder;
            _result = result;
            _sceneNavigator = sceneNavigator;
        }

        protected override void OnInitialize()
        {
            _viewHolder.BackToTitleButton.RegisterClick(HandleBackToTitle);
            _viewHolder.ResultView.TappedAfterFinished.Subscribe(_ => HandleBackToTitle()).AddTo(Disposables);
            ApplyLabels();
            // 負けたなら、負けた階層の1つ前まで突破している
            int clearedLayers = _result.IsCleared ? _result.ReachedLayer : _result.ReachedLayer - 1;
            _viewHolder.ResultView.PlayChallenge(
                _result.ReachedLayer,
                clearedLayers,
                _result.BestLayer,
                _result.IsNewRecord,
                LocalizationHelper.GetUiText(UiTextKey.ChallengeNewRecord));
        }

        protected override void OnLocaleChanged()
        {
            ApplyLabels();
        }

        private void ApplyLabels()
        {
            _viewHolder.TitleLabel.SetText(string.Format(
                LocalizationHelper.GetUiText(UiTextKey.ChallengeResult),
                ChallengeTextHelper.GetName(_result.Challenge)));
            _viewHolder.TokenRowLabel.SetText(LocalizationHelper.GetUiText(UiTextKey.ChallengeClearedLayers));
            _viewHolder.BackupRowLabel.SetText(LocalizationHelper.GetUiText(UiTextKey.ChallengeBestLayer));
            _viewHolder.RankLabel.SetText(LocalizationHelper.GetUiText(_result.IsCleared ? UiTextKey.ChallengeCleared : UiTextKey.ChallengeReachedLayer));
            _viewHolder.BackToTitleLabel.SetText(LocalizationHelper.GetUiText(UiTextKey.BackToTitle));
        }

        // ボタンとタップの両方から来るので、一度だけ移る
        private void HandleBackToTitle()
        {
            if (_isLeaving) return;
            _isLeaving = true;
            _sceneNavigator.LoadScene(new TitleSceneTransitionData());
        }
    }
}
