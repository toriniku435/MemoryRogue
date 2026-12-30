using ToriStudio.Framework2D.VContainer;
using ToriStudio.LocalData;

namespace Framework2DSample
{
    /// <summary>
    /// ルール（TapRoundModel）と表示をつなぐ。終わったら記録を保存し、結果のウインドウを開く
    /// </summary>
    public sealed class PlayPresenter : PresenterBase
    {
        private readonly PlayViewHolder _views;
        private readonly LocalDataFacade _localData;
        private readonly PlayWindowService _windowService;
        private readonly TapRoundModel _round;
        private bool _isRunning;

        public PlayPresenter(
            PlayViewHolder views,
            PlaySceneData data,
            LocalDataFacade localData,
            PlayWindowService windowService)
        {
            _views = views;
            _localData = localData;
            _windowService = windowService;
            _round = new TapRoundModel(data.RoundSeconds);
        }

        protected override void OnInitialize()
        {
            _views.PlayView.Ticked += HandleTicked;
            _views.TapButton.Clicked += HandleTapped;
            SetRunning(false);
        }

        protected override void OnDispose()
        {
            _views.PlayView.Ticked -= HandleTicked;
            _views.TapButton.Clicked -= HandleTapped;
        }

        protected override void OnLocaleChanged()
        {
        }

        public void StartRound()
        {
            SetRunning(true);
        }

        private void HandleTapped()
        {
            _round.Tap();
            Sync();
        }

        private void HandleTicked(float deltaSeconds)
        {
            if (!_isRunning) return;
            _round.Advance(deltaSeconds);
            Sync();
            if (_round.IsFinished)
            {
                Finish();
            }
        }

        private void Finish()
        {
            SetRunning(false);
            bool isBest = _localData.Get<BestScoreRepository>().TryUpdate(_round.Count);
            _windowService.ShowResult(_round.Count, isBest);
        }

        private void SetRunning(bool isRunning)
        {
            _isRunning = isRunning;
            _views.TapButton.SetInteractable(isRunning);
            Sync();
        }

        private void Sync()
        {
            _views.PlayView.Show(_round.Count, _round.RemainingSeconds);
        }
    }
}
