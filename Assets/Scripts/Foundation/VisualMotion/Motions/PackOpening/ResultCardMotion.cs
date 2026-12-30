using System;
using UnityEngine;
using UnityEngine.UI;

namespace ToriStudio.MemoryRogue.Foundation.VisualMotion
{
    /// <summary>
    /// 開封結果のカード1枚の動き: 横一線から開く、光を溜めて震える、横に返って表になる、一線に潰れて消える。
    /// 表になった回だけ Tick が知らせる。カーソルに反応させるかは、IsSettled を見て View が決める。
    /// </summary>
    [Serializable]
    public sealed class ResultCardMotion
    {
        /// <summary>めくる・消える動きの段階。出てくる動きはめくる動きと重なって進むので、ここに入れず時計を別に持つ。</summary>
        private enum Mode { Idle, Reveal, Disappear, Gone }

        // 出てくる動きは済んでいる
        private const float Appeared = float.MaxValue;

        [SerializeField] private RectTransform _body;
        [SerializeField] private CanvasGroup _canvasGroup;
        [SerializeField] private Image _rarityGlow;
        [SerializeField] private GameObject _backFace;
        [SerializeField][Min(0.01f)] private float _appearDuration = 0.18f;
        [SerializeField][Min(0.01f)] private float _disappearDuration = 0.12f;
        [SerializeField][Min(0.01f)] private float _flipDuration = 0.22f;
        // 返った後も縁を光らせ続けるときの濃さ
        [SerializeField][Range(0f, 1f)] private float _keptGlowAlpha = 0.5f;

        [NonSerialized] private Mode _mode;
        [NonSerialized] private float _delay;
        [NonSerialized] private float _time;
        [NonSerialized] private float _appearDelay;
        [NonSerialized] private float _appearTime = Appeared;
        [NonSerialized] private float _chargeDuration;
        [NonSerialized] private Color _glowColor;
        [NonSerialized] private bool _keepGlow;
        [NonSerialized] private bool _isFaceUp;

        public CanvasGroup Group => _canvasGroup;

        // 表になって、どの動きも残っていない
        public bool IsSettled => _isFaceUp && _mode == Mode.Idle && _appearTime == Appeared;

        public void PlayAppear(float delay, bool faceDown)
        {
            SetFaceUp(!faceDown);
            SetGlow(Color.clear);
            _mode = Mode.Idle;
            _appearDelay = delay;
            _appearTime = 0f;
            ApplyAppearPhase();
        }

        public void PlayReveal(float delay, float charge, Color glow, bool keepGlow)
        {
            _chargeDuration = charge;
            _glowColor = glow;
            _keepGlow = keepGlow;
            Begin(Mode.Reveal, delay);
            ApplyRevealPhase();
        }

        public void RevealImmediately(Color glow, bool keepGlow)
        {
            _mode = Mode.Idle;
            _appearTime = Appeared;
            SetFaceUp(true);
            ApplyRevealed(glow, keepGlow);
        }

        public void PlayDisappear(float delay)
        {
            _appearTime = Appeared;
            Begin(Mode.Disappear, delay);
            ApplyDisappearPhase();
        }

        // 表になった回だけ true
        public bool Tick(float deltaTime)
        {
            if (_appearTime != Appeared)
            {
                _appearTime += deltaTime;
                ApplyAppearPhase();
            }

            _time += deltaTime;
            switch (_mode)
            {
                case Mode.Reveal: return ApplyRevealPhase();
                case Mode.Disappear:
                    ApplyDisappearPhase();
                    return false;
                default: return false;
            }
        }

        private void Begin(Mode mode, float delay)
        {
            _mode = mode;
            _delay = delay;
            _time = 0f;
        }

        private void ApplyAppearPhase()
        {
            float p = Mathf.Clamp01((_appearTime - _appearDelay) / _appearDuration);
            ApplyAppear(p);
            if (p >= 1f)
            {
                _appearTime = Appeared;
            }
        }

        private bool ApplyRevealPhase()
        {
            float t = _time - _delay;
            if (t < 0f) return false;
            if (t < _chargeDuration)
            {
                ApplyCharge(t, t / _chargeDuration, _glowColor);
                return false;
            }

            float flip = Mathf.Clamp01((t - _chargeDuration) / _flipDuration);
            bool isFlippedNow = flip >= 0.5f && !_isFaceUp;
            if (isFlippedNow)
            {
                SetFaceUp(true);
            }
            ApplyFlip(flip, _glowColor, _keepGlow);
            if (flip >= 1f)
            {
                _mode = Mode.Idle;
            }
            return isFlippedNow;
        }

        private void ApplyDisappearPhase()
        {
            float p = Mathf.Clamp01((_time - _delay) / _disappearDuration);
            ApplyDisappear(p);
            if (p >= 1f)
            {
                _mode = Mode.Gone;
            }
        }

        private void SetFaceUp(bool isFaceUp)
        {
            _isFaceUp = isFaceUp;
            if (_backFace != null)
            {
                _backFace.SetActive(!isFaceUp);
            }
        }

        private void ApplyAppear(float p)
        {
            float open = EasingHelper.OutQuad(p);
            if (_body != null)
            {
                _body.localScale = new Vector3(Mathf.Lerp(1.2f, 1f, open), Mathf.Lerp(0.04f, 1f, open), 1f);
            }
            if (_canvasGroup != null)
            {
                bool flicker = p > 0f && p < 1f && MotionRandom.Shared.Chance(0.3f);
                _canvasGroup.alpha = p <= 0f ? 0f : (flicker ? 0.35f : 1f);
            }
        }

        private void ApplyCharge(float time, float p, Color glow)
        {
            float pulse = PulseHelper.Wave01(time, Mathf.Lerp(10f, 40f, p));
            SetGlow(ColorHelper.WithAlpha(glow, Mathf.Lerp(0.2f, 1f, p) * (0.6f + 0.4f * pulse)));
            if (_body != null)
            {
                _body.anchoredPosition = GlitchHelper.Tremble(p * 6f);
            }
        }

        private void ApplyFlip(float flip, Color glow, bool keepGlow)
        {
            if (_body != null)
            {
                _body.anchoredPosition = Vector2.zero;
                if (flip < 0.5f)
                {
                    _body.localScale = new Vector3(Mathf.Lerp(1f, 0f, flip * 2f), 1f + flip * 0.2f, 1f);
                }
                else
                {
                    float q = (flip - 0.5f) * 2f;
                    _body.localScale = new Vector3(CrtLineHelper.OpenScale(q, 0f), Mathf.Lerp(1.1f, 1f, q), 1f);
                }
            }

            float after = Mathf.Clamp01((flip - 0.5f) * 2f);
            float rest = keepGlow ? _keptGlowAlpha : 0f;
            SetGlow(ColorHelper.WithAlpha(glow, flip < 0.5f ? 1f : Mathf.Lerp(1f, rest, after)));
        }

        private void ApplyRevealed(Color glow, bool keepGlow)
        {
            if (_body != null)
            {
                _body.localScale = Vector3.one;
                _body.anchoredPosition = Vector2.zero;
            }
            SetGlow(keepGlow ? ColorHelper.WithAlpha(glow, _keptGlowAlpha) : Color.clear);
            if (_canvasGroup != null)
            {
                _canvasGroup.alpha = 1f;
            }
        }

        private void ApplyDisappear(float p)
        {
            if (_body != null)
            {
                _body.localScale = new Vector3(Mathf.Lerp(1f, 1.2f, p), Mathf.Lerp(1f, 0.04f, p * p), 1f);
            }
            if (_canvasGroup != null)
            {
                bool flicker = p > 0f && p < 1f && MotionRandom.Shared.Chance(0.35f);
                _canvasGroup.alpha = p >= 1f ? 0f : (flicker ? 0.35f : 1f);
            }
        }

        private void SetGlow(Color color)
        {
            if (_rarityGlow == null) return;
            _rarityGlow.gameObject.SetActive(color.a > 0.001f);
            _rarityGlow.color = color;
        }
    }
}
