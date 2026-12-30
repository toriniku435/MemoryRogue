using System;
using UnityEngine;
using UnityEngine.UI;

namespace ToriStudio.MemoryRogue.Foundation.VisualMotion
{
    /// <summary>
    /// ウインドウの枠・背後の暗さ・ノイズの帯・潰れるときの光の板を動かす開閉の動き。閉じるときは（グリッチ →）潰れる → 消える。
    /// 位置と暗さは最初に捕まえた開いた状態を基準にし、動きはそこからずらしてそこへ戻す。
    /// 表示の切り替えと音は View の仕事で、消え始めと閉じ終わりだけを Tick が知らせる。
    /// </summary>
    [Serializable]
    public sealed class WindowFrameMotion
    {
        /// <summary>開閉の段階。</summary>
        private enum Phase { Idle, Opening, Closing }

        [SerializeField] private RectTransform _window;
        [SerializeField] private CanvasGroup _windowGroup;
        // 入力も止める。未設定でもよい
        [SerializeField] private Graphic _scrim;
        // 未設定でもよい
        [SerializeField] private RectTransform[] _noiseBars;
        // 枠の一番手前に置く。これで潰れた線が光の線に見える。未設定でもよい
        [SerializeField] private Graphic _collapseFlash;
        [SerializeField][Min(0.01f)] private float _openDuration = 0.18f;
        // 0 なら、閉じる前のグリッチ無しですぐ潰れる
        [SerializeField][Min(0f)] private float _glitchDuration = 0f;
        [SerializeField][Min(0.01f)] private float _collapseDuration = 0.12f;
        [SerializeField][Min(0.01f)] private float _vanishDuration = 0.14f;
        [SerializeField][Min(0f)] private float _jitter = 16f;
        [SerializeField] private FlickerSettings _openFlicker = new FlickerSettings(0.3f, 0.4f);
        [SerializeField] private FlickerSettings _glitchFlicker = new FlickerSettings(0.35f, 0.35f);
        // 帯の位置と幅はウインドウの大きさに対する割合、高さはピクセル
        [SerializeField] private NoiseBarSettings _noise = new NoiseBarSettings(
            0.6f,
            new Vector2(-0.3f, 0.3f),
            new Vector2(-0.5f, 0.5f),
            new Vector2(0.2f, 0.7f),
            new Vector2(4f, 14f));

        [NonSerialized] private float _scrimAlpha = -1f;
        [NonSerialized] private Vector2 _windowPosition;
        [NonSerialized] private Phase _phase;
        [NonSerialized] private float _time;
        [NonSerialized] private bool _isVanishing;

        public RectTransform Window => _window;

        public bool IsClosing => _phase == Phase.Closing;

        private float CloseDuration => _glitchDuration + _collapseDuration + _vanishDuration;

        public void PlayOpen()
        {
            CaptureDefaults();
            Begin(Phase.Opening);
            ApplyOpenPhase();
        }

        public void PlayClose()
        {
            CaptureDefaults();
            Begin(Phase.Closing);
            ApplyClosePhase();
        }

        // 途中の状態を残さずに止める
        public void Stop()
        {
            CaptureDefaults();
            _phase = Phase.Idle;
            ResetVisuals();
        }

        public WindowFrameEvent Tick(float deltaTime)
        {
            if (_phase == Phase.Idle) return WindowFrameEvent.None;

            _time += deltaTime;
            if (_phase == Phase.Closing) return ApplyClosePhase();
            ApplyOpenPhase();
            return WindowFrameEvent.None;
        }

        private void Begin(Phase phase)
        {
            _phase = phase;
            _time = 0f;
            _isVanishing = false;
        }

        private void ApplyOpenPhase()
        {
            float p = Mathf.Clamp01(_time / _openDuration);
            ApplyOpen(p);
            if (p < 1f) return;
            Stop();
        }

        private WindowFrameEvent ApplyClosePhase()
        {
            ApplyCloseFade(Mathf.Clamp01(_time / CloseDuration));
            float collapseEnd = _glitchDuration + _collapseDuration;
            if (_time < _glitchDuration)
            {
                ApplyGlitch();
                return WindowFrameEvent.None;
            }
            if (_time < collapseEnd)
            {
                ApplyCollapse((_time - _glitchDuration) / _collapseDuration);
                return WindowFrameEvent.None;
            }
            if (_time < CloseDuration)
            {
                ApplyVanish((_time - collapseEnd) / _vanishDuration);
                if (_isVanishing) return WindowFrameEvent.None;
                _isVanishing = true;
                return WindowFrameEvent.Vanishing;
            }

            Stop();
            return WindowFrameEvent.Closed;
        }

        private void CaptureDefaults()
        {
            if (_scrimAlpha >= 0f) return;
            _windowPosition = _window.anchoredPosition;
            _scrimAlpha = _scrim != null ? _scrim.color.a : 0f;
        }

        private void ApplyOpen(float p)
        {
            float eased = EasingHelper.OutQuad(p);
            _window.anchoredPosition = _windowPosition;
            _window.localScale = new Vector3(1f, Mathf.Lerp(0.03f, 1f, eased), 1f);
            SetAlpha(p < 0.6f ? _openFlicker.Evaluate() : 1f);
            SetNoiseBarsActive(false);
            SetFade(eased);
        }

        private void ApplyGlitch()
        {
            bool shift = MotionRandom.Shared.Chance(0.5f);
            _window.anchoredPosition = _windowPosition + new Vector2(shift ? GlitchHelper.Jitter(_jitter) : 0f, 0f);
            _window.localScale = Vector3.one;
            SetAlpha(_glitchFlicker.Evaluate());
            ScatterNoiseBars();
        }

        private void ApplyCollapse(float p)
        {
            _window.anchoredPosition = _windowPosition;
            _window.localScale = new Vector3(Mathf.Lerp(1f, 1.04f, p), Mathf.Lerp(1f, 0.02f, p * p), 1f);
            SetAlpha(1f);
            SetNoiseBarsActive(false);
            SetFlash(p);
        }

        private void ApplyVanish(float p)
        {
            _window.localScale = new Vector3(Mathf.Lerp(1.04f, 0f, p * p), 0.02f, 1f);
            SetFlash(1f);
            SetAlpha(1f - p);
        }

        // 閉じる動きの全体を通した進み具合で、背後の暗さを引く
        private void ApplyCloseFade(float p)
        {
            SetFade(1f - EasingHelper.SmoothStep(p));
        }

        private void ResetVisuals()
        {
            _window.anchoredPosition = _windowPosition;
            _window.localScale = Vector3.one;
            SetAlpha(1f);
            SetNoiseBarsActive(false);
            SetFlash(0f);
            SetFade(1f);
        }

        private void SetFade(float amount)
        {
            if (_scrim == null) return;
            _scrim.color = ColorHelper.WithAlpha(_scrim.color, _scrimAlpha * amount);
        }

        private void SetAlpha(float alpha)
        {
            if (_windowGroup == null) return;
            _windowGroup.alpha = alpha;
        }

        private void SetFlash(float alpha)
        {
            if (_collapseFlash == null) return;
            _collapseFlash.gameObject.SetActive(alpha > 0f);
            _collapseFlash.color = ColorHelper.WithAlpha(_collapseFlash.color, alpha);
        }

        private void ScatterNoiseBars()
        {
            if (_noiseBars == null) return;
            Vector2 size = _window.rect.size;
            foreach (var bar in _noiseBars)
            {
                if (bar == null) continue;
                bool visible = _noise.TryScatter(size, new Vector2(size.x, 1f), null, out var noise);
                bar.gameObject.SetActive(visible);
                if (!visible) continue;
                bar.anchoredPosition = noise.Position;
                bar.sizeDelta = noise.Size;
            }
        }

        private void SetNoiseBarsActive(bool isActive)
        {
            if (_noiseBars == null) return;
            foreach (var bar in _noiseBars)
            {
                if (bar != null)
                {
                    bar.gameObject.SetActive(isActive);
                }
            }
        }
    }
}
