using System;
using ToriStudio.Framework2D.VContainer;
using ToriStudio.MemoryRogue.Features.Run;
using ToriStudio.MemoryRogue.Foundation.Localization;
using ToriStudio.MemoryRogue.TitleScene.Services;
using ToriStudio.MemoryRogue.TitleScene.UseCase;
using ToriStudio.MemoryRogue.TitleScene.Views;

namespace ToriStudio.MemoryRogue.TitleScene.Presenters
{
    /// <summary>
    /// モード選択ボタン一式を受け持ち、押されたモードで何を開くかを決める。ウインドウそのものは TitleWindowService。
    /// 中断したデータがあれば再開を尋ね、無いときだけ選択を開く。
    /// </summary>
    public sealed class TitleModePresenter : PresenterBase
    {
        private readonly TitleSceneViewHolder _viewHolder;
        private readonly TitleRunUseCase _runUseCase;
        private readonly TitleWindowService _windowService;

        public TitleModePresenter(
            TitleSceneViewHolder viewHolder,
            TitleRunUseCase runUseCase,
            TitleWindowService windowService)
        {
            _viewHolder = viewHolder;
            _runUseCase = runUseCase;
            _windowService = windowService;
        }

        protected override void OnInitialize()
        {
            foreach (var modeButton in _viewHolder.ModeButtons)
            {
                modeButton.Button.RegisterClick(() => HandleModeSelected(modeButton.Mode));
            }

            ApplyLabels();
        }

        protected override void OnLocaleChanged()
        {
            ApplyLabels();
        }

        private void HandleModeSelected(GameMode mode)
        {
            switch (mode)
            {
                case GameMode.Campaign:
                    OpenResumeOrSelect(RunMode.Campaign, _windowService.OpenEpisodeSelect);
                    return;
                case GameMode.Challenge:
                    OpenResumeOrSelect(RunMode.Challenge, _windowService.OpenChallengeSelect);
                    return;
                case GameMode.Collection:
                    _windowService.OpenCollection();
                    return;
                case GameMode.Options:
                    _windowService.OpenOptions();
                    return;
            }
        }

        private void OpenResumeOrSelect(RunMode runMode, Action openSelect)
        {
            if (_runUseCase.TryLoadSuspended(runMode, out var run))
            {
                _windowService.OpenResume(run);
                return;
            }
            openSelect.Invoke();
        }

        private void ApplyLabels()
        {
            foreach (var modeButton in _viewHolder.ModeButtons)
            {
                modeButton.SetLabel(LocalizationHelper.GetUiText(modeButton.Mode.ToUiTextKey()));
            }
        }
    }
}
