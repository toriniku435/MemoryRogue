using System;
using UnityEngine;
using UnityEngine.UI;

namespace ToriStudio.MemoryRogue.Foundation.VisualMotion
{
    /// <summary>
    /// ロゴに数秒おきに一瞬だけグリッチ（横ぶれ・シアン/マゼンタの残像・明滅）を乗せる。
    /// 残像はロゴと同じ文字をシーンに置いておく（文字は書き換えない）。
    /// </summary>
    [Serializable]
    public sealed class LogoGlitchMotion
    {
        [SerializeField] private Graphic _text;
        // ロゴの子でロゴと同じ文字。左右に逆向きにずらす
        [SerializeField] private Graphic[] _ghosts;
        [SerializeField] private float _jitter = 14f;
        [SerializeField] private GhostSettings _ghostShift = new GhostSettings(new Vector2(10f, 0f), 0.5f, 1.5f);
        [SerializeField] private FlickerSettings _flicker = new FlickerSettings(0.3f, 0.4f);
        [SerializeField] private IntermittentGlitchTimer _timer = new IntermittentGlitchTimer();

        [NonSerialized] private Vector2 _origin;

        public void Initialize()
        {
            _origin = _text.rectTransform.anchoredPosition;
            Apply(false);
        }

        public void Start()
        {
            _timer.Restart();
        }

        public void Tick(float deltaTime)
        {
            switch (_timer.Tick(deltaTime))
            {
                case GlitchTimerEvent.Tick:
                    Apply(true);
                    break;
                case GlitchTimerEvent.End:
                    Apply(false);
                    break;
            }
        }

        private void Apply(bool isOn)
        {
            _text.rectTransform.anchoredPosition = _origin + (isOn ? new Vector2(
                GlitchHelper.Jitter(_jitter),
                0f) : Vector2.zero);
            _text.color = ColorHelper.WithAlpha(_text.color, isOn ? _flicker.Evaluate() : 1f);
            for (int i = 0; i < _ghosts.Length; i++)
            {
                _ghosts[i].gameObject.SetActive(isOn);
                if (!isOn) continue;
                _ghosts[i].rectTransform.anchoredPosition = _ghostShift.Evaluate(i);
            }
        }
    }
}
