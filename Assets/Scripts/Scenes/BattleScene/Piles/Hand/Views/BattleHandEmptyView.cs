using UnityEngine;
using ToriStudio.Framework2D.VContainer;
using ToriStudio.MemoryRogue.Foundation.Views;
using ToriStudio.MemoryRogue.Foundation.VisualMotion;

namespace ToriStudio.MemoryRogue.BattleScene.Piles
{
    /// <summary>
    /// 手札が空のとき、手札の場所に出す説明（// BUFFER EMPTY、理由、すべきこと）の表示と開く動き。
    /// 出すか・何と書くかは BattleHandEmptyPresenter が決める。
    /// </summary>
    public sealed class BattleHandEmptyView : ManagedComponentBase
    {
        [SerializeField] private RectTransform _panel;
        [SerializeField] private CanvasGroup _canvasGroup;
        [SerializeField] private CommonText _messageText;
        [SerializeField] private CommonText _hintText;
        [SerializeField] private LineOpenMotion _openMotion = new LineOpenMotion(0.18f, 0.02f, flickerAlpha: 0.55f);
        [SerializeField] private HintPulseMotion _hint = new HintPulseMotion(new PulseSettings(
            PulseShape.Bounce,
            2.5f,
            0.55f));

        private bool _shown;

        protected override void OnInitialize()
        {
            _openMotion.Bind(_panel, _canvasGroup);
            _hint.Bind(_hintText);
        }

        protected override void OnUpdate()
        {
            float dt = MotionTimeHelper.Cap(Time.unscaledDeltaTime);
            _openMotion.Tick(dt);
            _hint.Tick(dt, isPulsing: _openMotion.IsFullyOpen);
        }

        public void Show(string message, string hint)
        {
            _messageText.SetText(message);
            _hintText.SetText(hint);
            if (_shown) return;

            _shown = true;
            gameObject.SetActive(true);
            _openMotion.Open();
            _hint.Restart();
        }

        public void Hide()
        {
            _shown = false;
            gameObject.SetActive(false);
        }
    }
}
