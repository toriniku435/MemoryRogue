using R3;
using UnityEngine;
using ToriStudio.Framework2D.VContainer;
using ToriStudio.MemoryRogue.Features.Palette;
using ToriStudio.MemoryRogue.Foundation.Views;
using ToriStudio.MemoryRogue.Foundation.VisualMotion;

namespace ToriStudio.MemoryRogue.Window.UnitUpgrade.Views
{
    /// <summary>
    /// ユニット強化の1項目（HP / メモリー上限）。今の値 → 次の値、段のゲージ、値段、強化ボタンを見せるだけ。
    /// 使えないものは押す前から見えるよう、払えないときは値段を警告色に、上限では MAX と出してボタンを押せなくする。
    /// </summary>
    public sealed class UnitUpgradeRowView : ManagedComponentBase
    {
        [SerializeField] private CommonText _label;
        [SerializeField] private CommonText _valueText;
        [SerializeField] private SegmentGaugeView _gauge;
        [SerializeField] private CommonText _costText;
        [SerializeField] private CommonButton _button;
        [SerializeField] private CommonText _buttonLabel;
        [SerializeField] private ScalePulseMotion _pulse = new ScalePulseMotion();

        [SerializeField] private Color _affordableColor = new Color(1f, 0.9f, 0f, 1f);
        [SerializeField] private Color _maxedColor = new Color(0.49f, 1f, 0.31f, 1f);
        [SerializeField] private GamePalette _palette;

        private readonly Subject<Unit> _upgradeClicked = new Subject<Unit>();
        public Observable<Unit> UpgradeClicked => _upgradeClicked;

        protected override void OnInitialize()
        {
            _button.RegisterClick(HandleClicked);
        }

        protected override void OnUpdate()
        {
            _pulse.Tick(MotionTimeHelper.Cap(Time.unscaledDeltaTime));
        }

        public void SetTexts(string label, string buttonLabel)
        {
            _label.SetText(label);
            _buttonLabel.SetText(buttonLabel);
        }

        public void Show(int current, int next, bool isMaxed, int level, int maxLevel, int cost, bool canAfford)
        {
            _valueText.SetText(isMaxed ? $"{current}" : $"{current} → {next}");
            _gauge.SetValue(level, maxLevel);
            _costText.SetText(isMaxed ? "MAX" : $"{cost} TKN");
            _costText.color = isMaxed ? _maxedColor : canAfford ? _affordableColor : _palette.Unmet;
            // 押せないボタンを押してもエラー音で応える（CommonButton）
            _button.interactable = !isMaxed && canAfford;
        }

        public void PlayUpgraded()
        {
            _pulse.Play();
        }

        private void HandleClicked()
        {
            _upgradeClicked.OnNext(Unit.Default);
        }
    }
}
