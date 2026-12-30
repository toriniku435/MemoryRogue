using System;
using R3;
using UnityEngine;
using UnityEngine.UI;
using ToriStudio.MemoryRogue.Common.PackageImpl.SoundPlayback;
using ToriStudio.MemoryRogue.Common.Views;

namespace ToriStudio.MemoryRogue.Window.Options.Views
{
    /// <summary>
    /// オプションのウインドウ（GameOptionsWindow.prefab、タイトル・マップ・バトル共通）。スライダー、言語・画面モードの切り替え、
    /// ユーザーデータの削除の行と下のボタンを持ち、操作を伝えるだけ。値を覚えるのも、確認も、閉じるのも Presenter。
    /// </summary>
    public sealed class GameOptionsWindowView : WindowViewBase
    {
        [SerializeField] private ClickArea _backgroundArea;
        [SerializeField] private CommonText _titleText;

        [Header("スライダー（整数の目盛り。1 目盛り = Step）")]
        [SerializeField] private SliderRow _bgmRow;
        [SerializeField] private SliderRow _seRow;
        [SerializeField] private SliderRow _speedRow;
        [SerializeField][Min(0.01f)] private float _volumeStep = 0.05f;
        [SerializeField][Min(0.01f)] private float _speedStep = 0.25f;

        [Header("切り替え")]
        [SerializeField] private OptionSelectorView _languageSelector;
        [SerializeField] private OptionSelectorView _displaySelector;

        [Header("ユーザーデータ（隠すと、その行の分だけウインドウを縮める）")]
        [SerializeField] private RectTransform _window;
        [SerializeField] private GameObject _userDataRow;
        [SerializeField][Min(0f)] private float _userDataRowHeight = 80f;
        [SerializeField] private CommonText _userDataLabel;
        [SerializeField] private CommonButton _deleteButton;
        [SerializeField] private CommonText _deleteLabel;

        [Header("ボタン")]
        [SerializeField] private CommonButton _resetButton;
        [SerializeField] private CommonText _resetLabel;
        [SerializeField] private CommonButton _cancelButton;
        [SerializeField] private CommonText _cancelLabel;
        [SerializeField] private CommonButton _applyButton;
        [SerializeField] private CommonText _applyLabel;

        [Serializable]
        /// <summary>スライダー1行（スライダーと値の文字）。</summary>
        private sealed class SliderRow
        {
            public CommonText Label;
            public CommonText Value;
            public Slider Slider;
        }

        private float _fullHeight = -1f;

        private readonly Subject<float> _bgmVolumeChanged = new Subject<float>();
        public Observable<float> BgmVolumeChanged => _bgmVolumeChanged;

        private readonly Subject<float> _seVolumeChanged = new Subject<float>();
        public Observable<float> SeVolumeChanged => _seVolumeChanged;

        private readonly Subject<float> _speedChanged = new Subject<float>();
        public Observable<float> SpeedChanged => _speedChanged;

        private readonly Subject<int> _languageStepped = new Subject<int>();
        public Observable<int> LanguageStepped => _languageStepped;

        private readonly Subject<int> _displayStepped = new Subject<int>();
        public Observable<int> DisplayStepped => _displayStepped;

        private readonly Subject<Unit> _deleteClicked = new Subject<Unit>();
        public Observable<Unit> DeleteClicked => _deleteClicked;

        private readonly Subject<Unit> _resetClicked = new Subject<Unit>();
        public Observable<Unit> ResetClicked => _resetClicked;

        private readonly Subject<Unit> _cancelRequested = new Subject<Unit>();
        public Observable<Unit> CancelRequested => _cancelRequested;

        private readonly Subject<Unit> _applyClicked = new Subject<Unit>();
        public Observable<Unit> ApplyClicked => _applyClicked;

        protected override void OnInitialize()
        {
            SetRange(_bgmRow.Slider, 0f, 1f, _volumeStep);
            SetRange(_seRow.Slider, 0f, 1f, _volumeStep);
            _bgmRow.Slider.onValueChanged.AddListener(HandleBgmChanged);
            _seRow.Slider.onValueChanged.AddListener(HandleSeChanged);
            _speedRow.Slider.onValueChanged.AddListener(HandleSpeedChanged);
            _languageSelector.Stepped.Subscribe(HandleLanguageStep);
            _displaySelector.Stepped.Subscribe(HandleDisplayStep);
            _deleteButton.RegisterClick(HandleDelete);
            _resetButton.RegisterClick(HandleReset);
            _cancelButton.RegisterClick(HandleCancel);
            _applyButton.RegisterClick(HandleApply);
            _backgroundArea.Clicked.Subscribe(_ => HandleBackgroundClicked());
        }

        public void SetTexts(OptionsTexts texts)
        {
            _titleText.SetText(texts.Title);
            _bgmRow.Label.SetText(texts.Bgm);
            _seRow.Label.SetText(texts.Se);
            _speedRow.Label.SetText(texts.Speed);
            _languageSelector.SetLabel(texts.Language);
            _displaySelector.SetLabel(texts.Display);
            _userDataLabel.SetText(texts.UserData);
            _deleteLabel.SetText(texts.Delete);
            _resetLabel.SetText(texts.Reset);
            _cancelLabel.SetText(texts.Cancel);
            _applyLabel.SetText(texts.Apply);
        }

        // 行は上から、ボタンは下から並べてあるので、隠した行の分だけ高さを縮めれば間が詰まる
        public void SetUserDataVisible(bool visible)
        {
            if (_userDataRow != null)
            {
                _userDataRow.SetActive(visible);
            }
            if (_window == null) return;
            if (_fullHeight < 0f)
            {
                _fullHeight = _window.sizeDelta.y;
            }
            _window.sizeDelta = new Vector2(
                _window.sizeDelta.x,
                visible ? _fullHeight : _fullHeight - _userDataRowHeight);
        }

        public void SetSpeedRange(float min, float max)
        {
            SetRange(_speedRow.Slider, min, max, _speedStep);
        }

        // スライダーを動かしたことにはしない
        public void SetValues(
            float bgm,
            float se,
            float speed,
            string language,
            string display,
            bool canChangeLanguage,
            bool canChangeDisplay)
        {
            _bgmRow.Slider.SetValueWithoutNotify(Mathf.Round(bgm / _volumeStep));
            _bgmRow.Value.SetText($"{Mathf.RoundToInt(bgm * 100)}%");
            _seRow.Slider.SetValueWithoutNotify(Mathf.Round(se / _volumeStep));
            _seRow.Value.SetText($"{Mathf.RoundToInt(se * 100)}%");
            _speedRow.Slider.SetValueWithoutNotify(Mathf.Round(speed / _speedStep));
            _speedRow.Value.SetText($"x{speed:0.00}");
            _languageSelector.SetValue(language);
            _languageSelector.SetInteractable(canChangeLanguage);
            _displaySelector.SetValue(display);
            _displaySelector.SetInteractable(canChangeDisplay);
        }

        public void SetButtonStates(bool canReset, bool canApply)
        {
            _resetButton.interactable = canReset;
            _applyButton.interactable = canApply;
        }

        public void Open()
        {
            PlayOpen();
        }

        private void OnDestroy()
        {
            _bgmRow.Slider.onValueChanged.RemoveListener(HandleBgmChanged);
            _seRow.Slider.onValueChanged.RemoveListener(HandleSeChanged);
            _speedRow.Slider.onValueChanged.RemoveListener(HandleSpeedChanged);
        }

        private void SetRange(Slider slider, float min, float max, float step)
        {
            slider.wholeNumbers = true;
            slider.minValue = Mathf.Round(min / step);
            slider.maxValue = Mathf.Round(max / step);
        }

        private void HandleBgmChanged(float value)
        {
            if (IsOpen)
            {
                _bgmVolumeChanged.OnNext(value * _volumeStep);
            }
        }

        // 動かした大きさがその場で分かるように試しに鳴らす
        private void HandleSeChanged(float value)
        {
            if (!IsOpen) return;
            _seVolumeChanged.OnNext(value * _volumeStep);
            SePlayer.PlaySe(SeId.Click);
        }

        private void HandleSpeedChanged(float value)
        {
            if (IsOpen)
            {
                _speedChanged.OnNext(value * _speedStep);
            }
        }

        private void HandleLanguageStep(int step)
        {
            if (IsOpen)
            {
                _languageStepped.OnNext(step);
            }
        }

        private void HandleDisplayStep(int step)
        {
            if (IsOpen)
            {
                _displayStepped.OnNext(step);
            }
        }

        private void HandleDelete()
        {
            if (IsOpen)
            {
                _deleteClicked.OnNext(Unit.Default);
            }
        }

        private void HandleReset()
        {
            if (IsOpen)
            {
                _resetClicked.OnNext(Unit.Default);
            }
        }

        private void HandleCancel()
        {
            if (IsOpen)
            {
                _cancelRequested.OnNext(Unit.Default);
            }
        }

        private void HandleApply()
        {
            if (IsOpen)
            {
                _applyClicked.OnNext(Unit.Default);
            }
        }

        // 背面のクリックはボタンと違って自分では鳴らないので、取り消しの音をここで鳴らす
        private void HandleBackgroundClicked()
        {
            if (!IsOpen) return;
            SePlayer.PlaySe(SeId.Cancel);
            _cancelRequested.OnNext(Unit.Default);
        }

        /// <summary>ウインドウの文言（Presenter がローカライズして渡す）。</summary>
        public struct OptionsTexts
        {
            public string Title;
            public string Bgm;
            public string Se;
            public string Speed;
            public string Language;
            public string Display;
            public string UserData;
            public string Delete;
            public string Reset;
            public string Cancel;
            public string Apply;
        }
    }
}
