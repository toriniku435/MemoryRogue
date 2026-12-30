using ToriStudio.Framework2D.VContainer;
using ToriStudio.MemoryRogue.Common.Localization;
using ToriStudio.MemoryRogue.Common.PackageImpl.SceneTransition;
using ToriStudio.MemoryRogue.Features.Run.Campaign;
using ToriStudio.MemoryRogue.ResultScene.Views;

namespace ToriStudio.MemoryRogue.ResultScene.Presenters
{
    /// <summary>
    /// ストーリーのリザルトを受け持つ Presenter。ラベルと成績を View に渡して演出を始め、「タイトルへ」で戻る。
    /// キャンペーンの状態は、次にタイトルでモードを選んだときに初期化される。
    /// </summary>
    public sealed class ResultPresenter : PresenterBase
    {
        private readonly ResultSceneViewHolder _viewHolder;
        private readonly CampaignResult _result;
        private readonly ISceneNavigator _sceneNavigator;

        public ResultPresenter(ResultSceneViewHolder viewHolder, CampaignResult result, ISceneNavigator sceneNavigator)
        {
            _viewHolder = viewHolder;
            _result = result;
            _sceneNavigator = sceneNavigator;
        }

        protected override void OnInitialize()
        {
            _viewHolder.BackToTitleButton.RegisterClick(HandleBackToTitle);
            ApplyLabels();
            _viewHolder.ResultView.Play(_result);
        }

        protected override void OnDispose()
        {
        }

        protected override void OnLocaleChanged()
        {
            ApplyLabels();
        }

        private void ApplyLabels()
        {
            _viewHolder.TitleLabel.SetText(LocalizationHelper.GetUiText(UiTextKey.Result));
            _viewHolder.TokenRowLabel.SetText(LocalizationHelper.GetUiText(UiTextKey.ResultRemainingTokens));
            _viewHolder.BackupRowLabel.SetText(LocalizationHelper.GetUiText(UiTextKey.ResultBackupBoosts));
            _viewHolder.ScoreLabel.SetText(LocalizationHelper.GetUiText(UiTextKey.Score));
            _viewHolder.RankLabel.SetText(LocalizationHelper.GetUiText(UiTextKey.Rank));
            _viewHolder.BackToTitleLabel.SetText(LocalizationHelper.GetUiText(UiTextKey.BackToTitle));
        }

        private void HandleBackToTitle()
        {
            _sceneNavigator.LoadScene(new TitleSceneTransitionData());
        }
    }
}
