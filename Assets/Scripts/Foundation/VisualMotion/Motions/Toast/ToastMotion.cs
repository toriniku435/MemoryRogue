using System;
using UnityEngine;
using UnityEngine.UI;

namespace ToriStudio.MemoryRogue.Foundation.VisualMotion
{
    /// <summary>
    /// 通知の出入り: 上から滑り込みつつ横一線から開き、明滅・ノイズの帯・色ずれの残像を乗せる。少し留まり、潰れてから上へ抜ける。
    /// 動かすのは外側の _slider と _panel のスケールだけ（中は Layout Group が並べるので触らない）。
    /// 文字は View が書く（出てくる間は DecodeProgress まで解読した文字にする）。残像も文字を差し替えるので Bind で受け取る。
    /// </summary>
    [Serializable]
    public sealed class ToastMotion
    {
        /// <summary>表示の段階。</summary>
        private enum Phase
        {
            Appearing,
            Holding,
            Disappearing,
        }

        // 表示位置はこの anchoredPosition（画面上端基準）
        [SerializeField] private RectTransform _slider;
        [SerializeField] private CanvasGroup _canvasGroup;
        [SerializeField] private RectTransform _panel;
        // 未設定でもよい
        [SerializeField] private Graphic[] _glitchBars;
        [SerializeField] private Color[] _glitchColors =
        {
            new Color(0f, 0.9411765f, 1f), new Color(1f, 0.18039216f, 0.76862746f), new Color(1f, 0.9019608f, 0f),
        };
        [SerializeField][Min(0.01f)] private float _appearDuration = 0.35f;
        [SerializeField] private float _displayDuration = 1.6f;
        [SerializeField][Min(0.01f)] private float _disappearDuration = 0.22f;
        [SerializeField] private float _shownY = -24f;
        [SerializeField] private float _hiddenY = 180f;
        // 毎フレーム変えると細かすぎて灰色に見える
        [SerializeField][Min(0.01f)] private float _glitchInterval = 0.04f;
        [SerializeField][Min(0f)] private float _jitter = 8f;
        [SerializeField] private FlickerSettings _flicker = new FlickerSettings(0.35f, 0.25f);
        // 帯の x と大きさはピクセル、y はパネルの高さの半分に対する割合
        [SerializeField] private NoiseBarSettings _noise = new NoiseBarSettings(
            0.7f,
            new Vector2(-40f, 40f),
            new Vector2(-1f, 1f),
            new Vector2(-120f, 40f),
            new Vector2(3f, 9f));
        [SerializeField] private GhostSettings _ghostShift = new GhostSettings(new Vector2(6f, 0f), 0.4f, 1.6f);

        [NonSerialized] private Graphic[] _ghosts;
        [NonSerialized] private Phase _phase;
        [NonSerialized] private float _phaseTime;
        [NonSerialized] private bool _isRefresh;
        [NonSerialized] private float _glitchTimer;

        // 1 なら全部読める
        public float DecodeProgress => _phase == Phase.Appearing ? Mathf.Clamp01(AppearProgress * 1.25f) : 1f;

        private float AppearProgress => Mathf.Clamp01(_phaseTime / _appearDuration);

        public void Bind(Graphic[] ghosts)
        {
            _ghosts = ghosts;
        }

        // もう出ていて消えかけでもなければ、滑り込みと開く動きは省いて中身だけ書き換える
        public void Play(bool isVisible)
        {
            _isRefresh = isVisible && _phase != Phase.Disappearing;
            _glitchTimer = 0f;
            Enter(Phase.Appearing);
            Apply();
        }

        // 消え終えた回だけ true
        public bool Tick(float deltaTime)
        {
            _phaseTime += deltaTime;
            _glitchTimer -= deltaTime;
            switch (_phase)
            {
                case Phase.Appearing when _phaseTime >= _appearDuration:
                    Enter(Phase.Holding);
                    break;
                case Phase.Holding when _phaseTime >= _displayDuration:
                    Enter(Phase.Disappearing);
                    break;
                case Phase.Disappearing when _phaseTime >= _disappearDuration:
                    return true;
            }

            Apply();
            return false;
        }

        private void Enter(Phase phase)
        {
            _phase = phase;
            _phaseTime = 0f;
        }

        private void Apply()
        {
            switch (_phase)
            {
                case Phase.Appearing:
                    ApplyAppear(AppearProgress);
                    break;
                case Phase.Holding:
                    ApplyHold();
                    break;
                case Phase.Disappearing:
                    ApplyDisappear(Mathf.Clamp01(_phaseTime / _disappearDuration));
                    break;
            }
        }

        private void ApplyAppear(float p)
        {
            if (_isRefresh)
            {
                SetPlacement(1f, 1f);
            }
            else
            {
                SetPlacement(
                    EasingHelper.OutCubic(Mathf.Clamp01(p * 2.5f)),
                    Mathf.Max(0.06f, EasingHelper.OutCubic(Mathf.Clamp01(p * 3f))));
            }
            SetGlitch(p < 0.85f, !_isRefresh && p < 0.6f);
        }

        private void ApplyHold()
        {
            SetPlacement(1f, 1f);
            SetGlitch(false, false);
        }

        private void ApplyDisappear(float p)
        {
            SetPlacement(
                1f - EasingHelper.InQuad(Mathf.Clamp01((p - 0.4f) / 0.6f)),
                Mathf.Max(0.04f, 1f - EasingHelper.InQuad(Mathf.Clamp01(p * 1.6f))));
            SetGlitch(true, true);
        }

        // slide: 0 = 画面外、1 = 表示位置
        private void SetPlacement(float slide, float openness)
        {
            if (_slider != null)
            {
                _slider.anchoredPosition = new Vector2(
                    _slider.anchoredPosition.x,
                    Mathf.Lerp(_hiddenY, _shownY, slide));
            }
            if (_panel != null)
            {
                _panel.localScale = new Vector3(1f, openness, 1f);
            }
        }

        private void SetGlitch(bool isActive, bool flicker)
        {
            if (!isActive)
            {
                if (_canvasGroup != null)
                {
                    _canvasGroup.alpha = 1f;
                }
                if (_slider != null)
                {
                    _slider.anchoredPosition = new Vector2(0f, _slider.anchoredPosition.y);
                }
                SetGhosts(false);
                SetBars(false);
                return;
            }

            if (_glitchTimer > 0f) return;
            _glitchTimer = _glitchInterval;

            if (_canvasGroup != null)
            {
                _canvasGroup.alpha = flicker ? _flicker.Evaluate() : 1f;
            }
            if (_slider != null)
            {
                _slider.anchoredPosition = new Vector2(GlitchHelper.Jitter(_jitter), _slider.anchoredPosition.y);
            }
            SetGhosts(true);
            SetBars(true);
        }

        private void SetGhosts(bool isActive)
        {
            if (_ghosts == null) return;
            for (int i = 0; i < _ghosts.Length; i++)
            {
                var ghost = _ghosts[i];
                if (ghost == null) continue;
                ghost.gameObject.SetActive(isActive);
                if (!isActive) continue;
                ghost.rectTransform.anchoredPosition = _ghostShift.Evaluate(i);
            }
        }

        private void SetBars(bool isActive)
        {
            if (_glitchBars == null || _panel == null) return;
            float halfHeight = _panel.rect.height * 0.5f;
            foreach (var bar in _glitchBars)
            {
                if (bar == null) continue;
                var noise = default(NoiseBar);
                bool show = isActive && _noise.TryScatter(
                    new Vector2(1f, halfHeight),
                    Vector2.one,
                    _glitchColors,
                    out noise);
                bar.gameObject.SetActive(show);
                if (!show) continue;

                var rt = bar.rectTransform;
                rt.anchoredPosition = noise.Position;
                rt.sizeDelta = noise.Size;
                bar.color = noise.Color;
            }
        }
    }
}
