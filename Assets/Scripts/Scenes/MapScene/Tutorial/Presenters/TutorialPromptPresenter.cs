using System;
using ToriStudio.Framework2D.VContainer;
using ToriStudio.MemoryRogue.Common.Localization;
using ToriStudio.MemoryRogue.Common.PackageImpl.WindowHosting;

namespace ToriStudio.MemoryRogue.MapScene.Tutorial
{
    /// <summary>
    /// 「チュートリアルを見ますか？」（見る / 見ない）を、マップで共用の確認ウインドウで尋ね、答えを MapTutorialUseCase へ返す。
    /// うっかり触れて「見ない」にならないよう、背面のクリックでは閉じない。
    /// </summary>
    public sealed class TutorialPromptPresenter : PresenterBase
    {
        private readonly Action<ConfirmShowData> _showConfirm;
        private readonly MapTutorialUseCase _tutorialUseCase;

        public TutorialPromptPresenter(Action<ConfirmShowData> showConfirm, MapTutorialUseCase tutorialUseCase)
        {
            _showConfirm = showConfirm;
            _tutorialUseCase = tutorialUseCase;
        }

        protected override void OnInitialize()
        {
            _tutorialUseCase.OnPromptRequested += Open;
        }

        protected override void OnDispose()
        {
            _tutorialUseCase.OnPromptRequested -= Open;
        }

        protected override void OnLocaleChanged() { }

        private void Open()
        {
            _showConfirm.Invoke(new ConfirmShowData(
                LocalizationHelper.GetUiText(UiTextKey.TutorialPrompt),
                LocalizationHelper.GetUiText(UiTextKey.TutorialPromptDetail),
                LocalizationHelper.GetUiText(UiTextKey.TutorialWatch),
                LocalizationHelper.GetUiText(UiTextKey.TutorialNoThanks),
                () => _tutorialUseCase.HandleAnswered(true),
                () => _tutorialUseCase.HandleAnswered(false),
                cancelOnBackground: false));
        }
    }
}
