using System;
using R3;
using ToriStudio.Framework2D.VContainer;
using ToriStudio.WindowHosting;
using ToriStudio.MemoryRogue.Foundation.Localization;
using ToriStudio.MemoryRogue.Foundation.Views;
using ToriStudio.MemoryRogue.PackageImpl.WindowHosting;
using ToriStudio.MemoryRogue.Window.UnitUpgrade.Models;
using ToriStudio.MemoryRogue.Window.UnitUpgrade.Views;

namespace ToriStudio.MemoryRogue.Window.UnitUpgrade.Presenters
{
    /// <summary>
    /// ユニット強化のウインドウを受け持つ Presenter。開くたびに今の値でモデルを作り、判定はすべてモデルに聞く。
    /// 強化は仮のもので、反映で確定して onUpgraded で伝える（保存先への書き戻しもマップのトークン表示もマップの仕事）。
    /// 確定していない強化があるのに閉じようとしたら、捨ててよいかを確かめる。
    /// </summary>
    public sealed class UnitUpgradePresenter : PresenterBase, IWindowPresenter<EmptyShowData>
    {
        private readonly UnitUpgradeWindowView _window;
        private readonly UnitUpgradeInitData _data;
        private readonly WindowHandler<ConfirmShowData> _confirm;
        private readonly Action<int, int, int> _onUpgraded;

        private UnitUpgradeModel _model;
        private IDisposable _modelSubscription;

        public bool IsOpen => _window.IsOpen;

        public UnitUpgradePresenter(UnitUpgradeWindowView window, UnitUpgradeInitData data)
        {
            _window = window;
            _data = data;
            _confirm = data.Confirm;
            _onUpgraded = data.OnUpgraded;
        }

        protected override void OnInitialize()
        {
            _window.CloseRequested.Subscribe(_ => HandleCloseRequested()).AddTo(Disposables);
            _window.ApplyClicked.Subscribe(_ => HandleApply()).AddTo(Disposables);
            _window.HpRow.UpgradeClicked.Subscribe(_ => HandleUpgradeHp()).AddTo(Disposables);
            _window.MemoryRow.UpgradeClicked.Subscribe(_ => HandleUpgradeMemory()).AddTo(Disposables);
            ApplyLabels();
        }

        protected override void OnDispose()
        {
            _modelSubscription?.Dispose();
        }

        protected override void OnLocaleChanged()
        {
            ApplyLabels();
        }

        public void HideImmediate()
        {
            _window.HideImmediate();
        }

        // 前回キャンセルした強化は残らず、ショップで減ったトークンも読み直す
        public void Open(EmptyShowData _)
        {
            if (_window.IsOpen) return;
            var current = _data.GetCurrent.Invoke();
            _modelSubscription?.Dispose();
            _model = new UnitUpgradeModel(current.Tokens, current.MaxHp, current.MaxMemory, _data.Rule);
            _modelSubscription = _model.Changed.Subscribe(_ => HandleModelChanged());
            _window.TokenCounter.SetValue(_model.Tokens);
            Sync();
            _window.Open();
        }

        public void Close()
        {
            _window.Close();
        }

        private void ApplyLabels()
        {
            string title = LocalizationHelper.GetUiText(UiTextKey.UnitUpgrade);
            string upgrade = LocalizationHelper.GetUiText(UiTextKey.UpgradeButton);
            _window.SetTexts(
                title,
                LocalizationHelper.GetUiText(UiTextKey.Tokens),
                LocalizationHelper.GetUiText(UiTextKey.Cancel),
                LocalizationHelper.GetUiText(UiTextKey.Apply));
            _window.HpRow.SetTexts(LocalizationHelper.GetUiText(UiTextKey.UpgradeHp), upgrade);
            _window.MemoryRow.SetTexts(LocalizationHelper.GetUiText(UiTextKey.UpgradeMemory), upgrade);
        }

        private void HandleUpgradeHp()
        {
            if (_model.TryUpgradeHp())
            {
                _window.HpRow.PlayUpgraded();
            }
        }

        private void HandleUpgradeMemory()
        {
            if (_model.TryUpgradeMemory())
            {
                _window.MemoryRow.PlayUpgraded();
            }
        }

        private void HandleApply()
        {
            if (!_model.Apply()) return;

            _onUpgraded.Invoke(_model.AppliedTokens, _model.AppliedHp, _model.AppliedMemory);
            _window.Close();
        }

        private void HandleCloseRequested()
        {
            if (!_model.IsDirty)
            {
                _window.Close();
                return;
            }

            // 確認をやめたら、強化のウインドウに戻る（仮に上げた分はそのまま）
            _confirm.Show(new ConfirmShowData(
                LocalizationHelper.GetUiText(UiTextKey.DiscardChangesMessage),
                null,
                LocalizationHelper.GetUiText(UiTextKey.DiscardChangesOk),
                LocalizationHelper.GetUiText(UiTextKey.Back),
                HandleDiscardConfirmed));
        }

        private void HandleDiscardConfirmed()
        {
            _model.Discard();
            _window.Close();
        }

        // 片方で払うともう片方も払えなくなることがあるので、両方を塗り直す
        private void HandleModelChanged()
        {
            Sync();
            _window.TokenCounter.CountTo(_model.Tokens);
        }

        private void Sync()
        {
            _window.HpRow.Show(
                _model.Hp,
                _model.NextHp,
                _model.IsHpMaxed,
                _model.HpLevel,
                _model.HpMaxLevel,
                _model.HpCost,
                _model.CanUpgradeHp);
            _window.MemoryRow.Show(
                _model.Memory,
                _model.NextMemory,
                _model.IsMemoryMaxed,
                _model.MemoryLevel,
                _model.MemoryMaxLevel,
                _model.MemoryCost,
                _model.CanUpgradeMemory);
            _window.SetApplyInteractable(_model.IsDirty);
        }
    }
}
