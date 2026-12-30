using ToriStudio.Framework2D.VContainer;
using ToriStudio.MemoryRogue.Foundation.Localization;

namespace ToriStudio.MemoryRogue.MapScene.Tutorial
{
    /// <summary>
    /// マップの「チュートリアル」ボタンのラベルとクリック。見直す流れは MapTutorialUseCase.Replay に任せる。
    /// </summary>
    public sealed class MapTutorialButtonPresenter : PresenterBase
    {
        private readonly MapTutorialViews _views;
        private readonly MapTutorialUseCase _tutorialUseCase;

        public MapTutorialButtonPresenter(MapTutorialViews views, MapTutorialUseCase tutorialUseCase)
        {
            _views = views;
            _tutorialUseCase = tutorialUseCase;
        }

        protected override void OnInitialize()
        {
            _views.TutorialButton.RegisterClick(HandleClicked);
            ApplyLabel();
        }

        protected override void OnDispose()
        {
        }

        protected override void OnLocaleChanged()
        {
            ApplyLabel();
        }

        private void ApplyLabel()
        {
            _views.TutorialLabel.SetText(LocalizationHelper.GetUiText(UiTextKey.Tutorial));
        }

        private void HandleClicked()
        {
            _tutorialUseCase.Replay();
        }
    }
}
