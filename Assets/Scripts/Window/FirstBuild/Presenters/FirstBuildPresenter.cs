using ToriStudio.Framework2D.VContainer;
using ToriStudio.WindowHosting;
using ToriStudio.MemoryRogue.Features.CardPacks;
using ToriStudio.MemoryRogue.Features.Cards;
using ToriStudio.MemoryRogue.Foundation.Localization;
using ToriStudio.MemoryRogue.Foundation.Message;
using ToriStudio.MemoryRogue.PackageImpl.WindowHosting;

namespace ToriStudio.MemoryRogue.Window.FirstBuild.Presenters
{
    /// <summary>
    /// キャンペーンの最初に開けたパック（ファーストビルド）を、マップの上で開封演出として見せる。
    /// 中身とデッキはもう決まって保存済みで、ここは見せるだけ。閉じたら、デッキにセットしたことをトーストで伝える。
    /// </summary>
    public sealed class FirstBuildPresenter : PresenterBase, IWindowPresenter<FirstBuildShowData>
    {
        private readonly PackOpeningWindowView _view;

        private FirstBuildShowData _request;

        public bool IsOpen => _view.IsOpen;

        public FirstBuildPresenter(PackOpeningWindowView view)
        {
            _view = view;
        }

        protected override void OnInitialize()
        {
            _view.CloseButton.RegisterClick(Close);
        }

        protected override void OnDispose()
        {
        }

        protected override void OnLocaleChanged()
        {
            if (_request == null) return;

            ApplyTexts();
            _view.RefreshTexts();
        }

        // カードが無ければ（再開したときなど）何もしない
        public void Open(FirstBuildShowData request)
        {
            if (request == null || request.Cards == null || request.Cards.Count == 0) return;

            _request = request;
            ApplyTexts();
            _view.Show(_request.Cards, HandleCardHovered, HandleCardUnhovered);
        }

        public void Close()
        {
            _view.Close();
            if (_request != null)
            {
                MessageUseCase.ShowMessage(string.Format(
                    LocalizationHelper.GetUiText(UiTextKey.FirstBuildDeckSet),
                    _request.DeckCount));
            }
        }

        public void HideImmediate()
        {
            _view.Hide();
        }

        private void ApplyTexts()
        {
            _view.TitleText.SetText(string.Format(
                LocalizationHelper.GetUiText(UiTextKey.FirstBuildTitle),
                _request.PackCount));
            _view.CloseLabel.SetText(LocalizationHelper.GetUiText(UiTextKey.FirstBuildConfirm));
        }

        private void HandleCardHovered(CardData card)
        {
            _view.ShowDetail(card);
        }

        private void HandleCardUnhovered(CardData card)
        {
            _view.HideDetail();
        }
    }
}
