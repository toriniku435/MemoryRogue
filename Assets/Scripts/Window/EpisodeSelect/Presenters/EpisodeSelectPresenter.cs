using System;
using R3;
using ToriStudio.Framework2D.VContainer;
using ToriStudio.WindowHosting;
using ToriStudio.MemoryRogue.Features.Run.Campaign;
using ToriStudio.MemoryRogue.Foundation.Localization;
using ToriStudio.MemoryRogue.Foundation.Message;
using ToriStudio.MemoryRogue.PackageImpl.WindowHosting;
using ToriStudio.MemoryRogue.Window.EpisodeSelect.Views;

namespace ToriStudio.MemoryRogue.Window.EpisodeSelect.Presenters
{
    /// <summary>
    /// エピソード選択ウインドウを受け持つ Presenter。選べるエピソードは確認してから onEpisodeChosen で伝え、まだ選べないものは条件を伝える。
    /// どのエピソードが選べるか・クリアのランクは初期化データの Func で開くたびに聞き、選ばれた後のことは知らない。
    /// </summary>
    public sealed class EpisodeSelectPresenter : PresenterBase, IWindowPresenter<EmptyShowData>
    {
        private readonly EpisodeSelectWindowView _view;
        private readonly WindowHandler<ConfirmShowData> _confirm;
        private readonly Func<int, bool> _isUnlocked;
        private readonly Func<int, int> _getRequiredEpisode;
        private readonly Action<int> _onEpisodeChosen;
        private readonly Func<int, CampaignRank?> _getBestRank;

        public bool IsOpen => _view.IsOpen;

        public EpisodeSelectPresenter(
            EpisodeSelectWindowView view,
            WindowHandler<ConfirmShowData> confirm,
            Func<int, bool> isUnlocked,
            Func<int, int> getRequiredEpisode,
            Action<int> onEpisodeChosen,
            Func<int, CampaignRank?> getBestRank)
        {
            _getBestRank = getBestRank;
            _view = view;
            _confirm = confirm;
            _isUnlocked = isUnlocked;
            _getRequiredEpisode = getRequiredEpisode;
            _onEpisodeChosen = onEpisodeChosen;
        }

        protected override void OnInitialize()
        {
            _view.EpisodeClicked.Subscribe(HandleEpisodeClicked).AddTo(Disposables);
            _view.UnavailableEpisodeClicked.Subscribe(HandleUnavailableEpisodeClicked).AddTo(Disposables);
            _view.CloseRequested.Subscribe(_ => Close()).AddTo(Disposables);
            ApplyTexts();
        }

        protected override void OnLocaleChanged()
        {
            ApplyTexts();
        }

        public void HideImmediate()
        {
            _view.HideImmediate();
        }

        public void Open(EmptyShowData _)
        {
            ApplyTexts();
            _view.Open();
        }

        public void Close()
        {
            _view.Close();
        }

        private void ApplyTexts()
        {
            _view.SetTexts(
                LocalizationHelper.GetUiText(UiTextKey.EpisodeSelect),
                LocalizationHelper.GetUiText(UiTextKey.Close));
            for (int i = 0; i < _view.EpisodeCount; i++)
            {
                _view.ShowEpisode(i, EpisodeName(i), _isUnlocked.Invoke(i), _getBestRank.Invoke(i));
            }
        }

        private string EpisodeName(int index)
        {
            return string.Format(LocalizationHelper.GetUiText(UiTextKey.EpisodeName), index + 1);
        }

        private void HandleEpisodeClicked(int index)
        {
            _confirm.Show(new ConfirmShowData(
                string.Format(LocalizationHelper.GetUiText(UiTextKey.EpisodeStartConfirm), EpisodeName(index)), null,
                LocalizationHelper.GetUiText(UiTextKey.EpisodeStartOk), LocalizationHelper.GetUiText(UiTextKey.Back),
                () =>
                {
                    Close();
                    _onEpisodeChosen.Invoke(index);
                }));
        }

        private void HandleUnavailableEpisodeClicked(int index)
        {
            int required = _getRequiredEpisode.Invoke(index);
            MessageUseCase.ShowMessage(required >= 0
                ? string.Format(LocalizationHelper.GetUiText(UiTextKey.EpisodeUnlockCondition), EpisodeName(required))
                : string.Format(LocalizationHelper.GetUiText(UiTextKey.EpisodeNotAvailable), EpisodeName(index)));
        }
    }
}
