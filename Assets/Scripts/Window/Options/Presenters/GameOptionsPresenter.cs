using System;
using System.Collections.Generic;
using System.Linq;
using R3;
using ToriStudio.Framework2D.VContainer;
using ToriStudio.LocalData;
using ToriStudio.WindowHosting;
using ToriStudio.MemoryRogue.Common.Localization;
using ToriStudio.MemoryRogue.Common.Message;
using ToriStudio.MemoryRogue.Common.PackageImpl.LocalData;
using ToriStudio.MemoryRogue.Common.PackageImpl.SoundPlayback;
using ToriStudio.MemoryRogue.Common.PackageImpl.WindowHosting;
using ToriStudio.MemoryRogue.Common.Settings;
using ToriStudio.MemoryRogue.Window.Options.Models;
using ToriStudio.MemoryRogue.Window.Options.Views;

namespace ToriStudio.MemoryRogue.Window.Options.Presenters
{
    /// <summary>
    /// オプション（タイトル・マップ・バトル共通）を受け持つ Presenter。編集は GameOptionsModel に溜め、反映で GameSettings に書いて保存し、
    /// 画面モードと言語を当てる。変更のあるキャンセルとユーザーデータの削除は確認してから（onDeleteUserData が無ければ削除の行は隠す）。
    /// 音量だけは、動かした大きさが分かるよう編集中もその音量で鳴らす（閉じたら設定の値に戻す）。
    /// </summary>
    public sealed class GameOptionsPresenter : PresenterBase, IWindowPresenter<EmptyShowData>
    {
        private readonly GameOptionsWindowView _window;
        private readonly LocalDataFacade _localData;
        private readonly SoundPlayer _soundPlayer;
        private readonly WindowHandler<ConfirmShowData> _confirm;
        private readonly Action _onDeleteUserData;

        private GameOptionsModel _model;
        private IDisposable _modelSubscription;
        private IReadOnlyList<LocaleOption> _locales = new LocaleOption[0];

        public bool IsOpen => _window.IsOpen;

        public GameOptionsPresenter(
            GameOptionsWindowView window,
            LocalDataFacade localData,
            SoundPlayer soundPlayer,
            WindowHandler<ConfirmShowData> confirm,
            Action onDeleteUserData = null)
        {
            _window = window;
            _localData = localData;
            _soundPlayer = soundPlayer;
            _confirm = confirm;
            _onDeleteUserData = onDeleteUserData;
        }

        protected override void OnInitialize()
        {
            _window.BgmVolumeChanged.Subscribe(HandleBgmChanged).AddTo(Disposables);
            _window.SeVolumeChanged.Subscribe(HandleSeChanged).AddTo(Disposables);
            _window.SpeedChanged.Subscribe(HandleSpeedChanged).AddTo(Disposables);
            _window.LanguageStepped.Subscribe(HandleLanguageStep).AddTo(Disposables);
            _window.DisplayStepped.Subscribe(HandleDisplayStep).AddTo(Disposables);
            _window.DeleteClicked.Subscribe(_ => HandleDelete()).AddTo(Disposables);
            _window.ResetClicked.Subscribe(_ => HandleReset()).AddTo(Disposables);
            _window.CancelRequested.Subscribe(_ => HandleCancel()).AddTo(Disposables);
            _window.ApplyClicked.Subscribe(_ => HandleApply()).AddTo(Disposables);

            _window.SetUserDataVisible(_onDeleteUserData != null);
            _window.SetSpeedRange(GameSettings.MinBattleSpeed, GameSettings.MaxBattleSpeed);
            ApplyTexts();
        }

        protected override void OnDispose()
        {
            _modelSubscription?.Dispose();
            _soundPlayer.EndVolumePreview();
        }

        // 反映で言語が変わったときも、ここで文言を読み直す
        protected override void OnLocaleChanged()
        {
            ApplyTexts();
            if (_model != null)
            {
                Sync();
            }
        }

        public void HideImmediate()
        {
            _window.HideImmediate();
        }

        // 開くたびに、今の設定から編集をやり直す
        public void Open(EmptyShowData _)
        {
            if (_window.IsOpen) return;

            _locales = LocalizationHelper.GetAvailableLocales();
            _modelSubscription?.Dispose();
            var settings = _localData.Settings();
            _model = new GameOptionsModel(
                settings.BgmVolume,
                settings.SeVolume,
                settings.BattleSpeed,
                _locales.Select(locale => locale.Code).ToList(),
                LocalizationHelper.GetSelectedLocaleCode(),
                settings.Fullscreen);
            _modelSubscription = _model.Changed.Subscribe(_ => Sync());
            Sync();
            _window.Open();
        }

        public void Close()
        {
            _soundPlayer.EndVolumePreview();
            _window.Close();
        }

        private void ApplyTexts()
        {
            _window.SetTexts(new GameOptionsWindowView.OptionsTexts
            {
                Title = LocalizationHelper.GetUiText(UiTextKey.Options),
                Bgm = LocalizationHelper.GetUiText(UiTextKey.BgmVolume),
                Se = LocalizationHelper.GetUiText(UiTextKey.SeVolume),
                Speed = LocalizationHelper.GetUiText(UiTextKey.BattleSpeed),
                Language = LocalizationHelper.GetUiText(UiTextKey.Language),
                Display = LocalizationHelper.GetUiText(UiTextKey.DisplayMode),
                UserData = LocalizationHelper.GetUiText(UiTextKey.UserData),
                Delete = LocalizationHelper.GetUiText(UiTextKey.DeleteUserData),
                Reset = LocalizationHelper.GetUiText(UiTextKey.ResetToDefault),
                Cancel = LocalizationHelper.GetUiText(UiTextKey.Cancel),
                Apply = LocalizationHelper.GetUiText(UiTextKey.Apply),
            });
        }

        private void Sync()
        {
            _soundPlayer.PreviewVolumes(_model.BgmVolume, _model.SeVolume);
            _window.SetValues(
                _model.BgmVolume,
                _model.SeVolume,
                _model.BattleSpeed,
                LocaleName(_model.LocaleCode),
                LocalizationHelper.GetUiText(_model.Fullscreen ? UiTextKey.Fullscreen : UiTextKey.Windowed),
                canChangeLanguage: _locales.Count > 1,
                canChangeDisplay: GameSettingsApplier.CanChangeDisplay);
            _window.SetButtonStates(canReset: !_model.IsDefault, canApply: _model.IsDirty);
        }

        private string LocaleName(string code)
        {
            foreach (var locale in _locales)
            {
                if (locale.Code == code) return locale.Name;
            }
            return code;
        }

        private void HandleBgmChanged(float volume) => _model?.SetBgmVolume(volume);
        private void HandleSeChanged(float volume) => _model?.SetSeVolume(volume);
        private void HandleSpeedChanged(float speed) => _model?.SetBattleSpeed(speed);
        private void HandleLanguageStep(int step) => _model?.StepLocale(step);

        // 画面モードは2つしかないので、どちらの矢印でも入れ替える
        private void HandleDisplayStep(int step)
        {
            if (_model != null)
            {
                _model.SetFullscreen(!_model.Fullscreen);
            }
        }

        private void HandleReset() => _model?.ResetToDefault();

        private void HandleApply()
        {
            if (_model == null) return;

            var settings = _localData.Settings();
            settings.SetBgmVolume(_model.BgmVolume);
            settings.SetSeVolume(_model.SeVolume);
            settings.SetBattleSpeed(_model.BattleSpeed);
            settings.SetLocaleCode(_model.LocaleCode);
            settings.SetFullscreen(_model.Fullscreen);
            _localData.SaveSettings();
            Close();
            GameSettingsApplier.ApplyDisplay(settings);
            GameSettingsApplier.ApplyLocale(settings);
        }

        private void HandleCancel()
        {
            if (_model == null || !_model.IsDirty)
            {
                Close();
                return;
            }

            _confirm.Show(new ConfirmShowData(
                LocalizationHelper.GetUiText(UiTextKey.DiscardChangesMessage),
                null,
                LocalizationHelper.GetUiText(UiTextKey.DiscardChangesOk),
                LocalizationHelper.GetUiText(UiTextKey.Back),
                Close));
        }

        // オプションのウインドウは開いたまま
        private void HandleDelete()
        {
            if (_onDeleteUserData == null) return;
            _confirm.Show(new ConfirmShowData(
                LocalizationHelper.GetUiText(UiTextKey.DeleteUserDataConfirm),
                LocalizationHelper.GetUiText(UiTextKey.DeleteUserDataDetail),
                LocalizationHelper.GetUiText(UiTextKey.DeleteUserDataOk), LocalizationHelper.GetUiText(UiTextKey.Back),
                () =>
                {
                    _onDeleteUserData.Invoke();
                    MessageUseCase.ShowMessage(LocalizationHelper.GetUiText(UiTextKey.UserDataDeleted));
                }));
        }
    }
}
