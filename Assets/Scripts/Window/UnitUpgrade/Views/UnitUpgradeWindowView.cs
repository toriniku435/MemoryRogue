using R3;
using UnityEngine;
using ToriStudio.MemoryRogue.Foundation.Views;

namespace ToriStudio.MemoryRogue.Window.UnitUpgrade.Views
{
    /// <summary>
    /// ユニット強化のウインドウ（UnitUpgradeWindow.prefab）。トークンと2項目、キャンセルと反映を持つ。
    /// 閉じたいこと・確定したいことを伝えるだけで、確定も確認も閉じるのも Presenter。
    /// </summary>
    public sealed class UnitUpgradeWindowView : ClosableWindowViewBase
    {
        [SerializeField] private CommonText _titleText;
        [SerializeField] private CommonText _tokenLabel;
        [SerializeField] private TokenCounterView _tokenCounter;
        [SerializeField] private UnitUpgradeRowView _hpRow;
        [SerializeField] private UnitUpgradeRowView _memoryRow;
        [SerializeField] private CommonButton _applyButton;
        [SerializeField] private CommonText _applyLabel;

        private readonly Subject<Unit> _applyClicked = new Subject<Unit>();
        public Observable<Unit> ApplyClicked => _applyClicked;

        public UnitUpgradeRowView HpRow => _hpRow;
        public UnitUpgradeRowView MemoryRow => _memoryRow;
        public TokenCounterView TokenCounter => _tokenCounter;

        protected override void OnInitializeWindow()
        {
            _applyButton.RegisterClick(HandleApply);
        }

        public void SetTexts(string title, string tokenLabel, string cancelLabel, string applyLabel)
        {
            _titleText.SetText(title);
            _tokenLabel.SetText(tokenLabel);
            SetCloseText(cancelLabel);
            _applyLabel.SetText(applyLabel);
        }

        public void SetApplyInteractable(bool interactable)
        {
            _applyButton.interactable = interactable;
        }

        private void HandleApply()
        {
            if (IsOpen)
            {
                _applyClicked.OnNext(Unit.Default);
            }
        }
    }
}
