using System;
using UnityEngine;
using UnityEngine.UI;

namespace ToriStudio.MemoryRogue.Foundation.VisualMotion
{
    /// <summary>
    /// カード1枚の見た目の動き（格子に沿った移動、横一線を経る登場・退場、選択中の縁の脈打ち）。行き先は外が決め、ここは寄せるだけ。
    /// 登場と退場が終わった回だけ Tick が知らせる。押せるかどうかや、退場の後の片付けは View が持つ。
    /// 大きさは最初に捕まえた元の大きさ（プレハブの縮尺）に掛ける。
    /// 横ぶれと明滅は _glitchInterval ごとにだけ振り直す（毎フレーム変えると細かすぎて見えない）。
    /// </summary>
    [Serializable]
    public sealed class CardFlightMotion
    {
        /// <summary>
        /// 今どの動きを再生しているか。
        /// </summary>
        private enum State
        {
            Idle,
            Moving,
            Entering,
            Exiting,
        }

        // 実行されたカードが膨らむ倍率
        private const float ExecuteSwell = 1.12f;

        [SerializeField] private RectTransform _root;
        [SerializeField] private CanvasGroup _canvasGroup;
        // 未設定でもよい
        [SerializeField] private Graphic _selectGlow;
        // 未設定でもよい
        [SerializeField] private Graphic _flash;
        [Header("長さ（秒）")]
        [SerializeField][Min(0.01f)] private float _moveDuration = 0.16f;
        [SerializeField][Min(0.01f)] private float _enterDuration = 0.3f;
        [SerializeField][Min(0.01f)] private float _executeFlashDuration = 0.12f;
        [SerializeField][Min(0.01f)] private float _collapseDuration = 0.14f;
        [SerializeField][Min(0.01f)] private float _travelDuration = 0.2f;
        [SerializeField] private float _selectGlitchDuration = 0.12f;

        [Header("見た目")]
        [SerializeField] private Color _selectColor = new Color(0f, 0.94f, 1f, 1f);
        // 0 ならなめらかに動く
        [SerializeField][Min(0f)] private float _step = 8f;
        [SerializeField][Min(0.01f)] private float _glitchInterval = 0.04f;
        [SerializeField] private float _jitter = 10f;
        [SerializeField] private FlickerSettings _selectFlicker = new FlickerSettings(0.35f, 0.25f);
        [SerializeField] private PulseSettings _glowPulse = new PulseSettings(PulseShape.Wave, 8f, 0.2f);

        [NonSerialized] private bool _isInitialized;
        [NonSerialized] private Vector3 _baseScale;
        [NonSerialized] private State _state;
        [NonSerialized] private Vector2 _from;
        [NonSerialized] private Vector2 _to;
        [NonSerialized] private float _time;
        [NonSerialized] private float _delay;
        [NonSerialized] private bool _withFlash;
        [NonSerialized] private bool _isSelected;
        [NonSerialized] private float _selectGlitchLeft;
        [NonSerialized] private float _glitchTimer;
        [NonSerialized] private float _jitterX;
        [NonSerialized] private float _flicker = 1f;

        public CanvasGroup Group => _canvasGroup;

        public bool IsExiting => _state == State.Exiting;

        private bool IsSelectGlitching => _selectGlitchLeft > 0f;

        public void ResetForReuse()
        {
            EnsureInitialized();
            _state = State.Idle;
            _isSelected = false;
            _selectGlitchLeft = 0f;
            _jitterX = 0f;
            _flicker = 1f;
            _root.localScale = _baseScale;
            SetAlpha(1f);
            SetGraphicAlpha(_selectGlow, 0f);
            SetGraphicAlpha(_flash, 0f);
        }

        public void SnapTo(Vector2 position)
        {
            EnsureInitialized();
            _to = position;
            if (_state == State.Moving)
            {
                _state = State.Idle;
            }
            if (_state == State.Idle)
            {
                _root.anchoredPosition = position;
            }
        }

        // 登場中なら行き先だけ差し替え、退場中なら無視する
        public void MoveTo(Vector2 position)
        {
            EnsureInitialized();
            if (_state == State.Exiting) return;
            if (_state == State.Entering)
            {
                _to = position;
                return;
            }
            if (_state == State.Idle && (position - _root.anchoredPosition).sqrMagnitude < 0.01f)
            {
                _to = position;
                return;
            }

            Begin(State.Moving, _root.anchoredPosition, position, 0f);
        }

        public void PlayEnter(Vector2 from, Vector2 to, float delay)
        {
            EnsureInitialized();
            Begin(State.Entering, from, to, delay);
            Apply();
        }

        // withFlash: 実行されたカードの去り方。白く光って膨らんでから飛ぶ
        public void PlayExit(Vector2 to, bool withFlash, float delay)
        {
            EnsureInitialized();
            _withFlash = withFlash;
            _isSelected = false;
            Begin(State.Exiting, _root.anchoredPosition, to, delay);
            Apply();
            SetGraphicAlpha(_selectGlow, 0f);
        }

        public void SetSelected(bool isSelected)
        {
            EnsureInitialized();
            if (_isSelected == isSelected) return;
            _isSelected = isSelected;
            _selectGlitchLeft = _selectGlitchDuration;
        }

        // time は縁の脈打ちに使う。まだ一度も動かしていないカード（手札以外に置いた見本など）には触らない
        public CardFlightEvent Tick(float deltaTime, float time)
        {
            if (!_isInitialized) return CardFlightEvent.None;

            _time += deltaTime;
            _selectGlitchLeft -= deltaTime;
            TickGlitch(deltaTime);
            var flightEvent = Apply();
            ApplySelectGlow(time);
            return flightEvent;
        }

        private void EnsureInitialized()
        {
            if (_isInitialized) return;
            _isInitialized = true;
            _baseScale = _root.localScale;
        }

        private void Begin(State state, Vector2 from, Vector2 to, float delay)
        {
            _state = state;
            _from = from;
            _to = to;
            _delay = delay;
            _time = 0f;
        }

        private void TickGlitch(float deltaTime)
        {
            _glitchTimer -= deltaTime;
            if (_glitchTimer > 0f) return;
            _glitchTimer = _glitchInterval;
            _jitterX = GlitchHelper.Jitter(_jitter);
            _flicker = _selectFlicker.Evaluate();
        }

        private CardFlightEvent Apply()
        {
            switch (_state)
            {
                case State.Moving: return ApplyMove();
                case State.Entering: return ApplyEnter();
                case State.Exiting: return ApplyExit();
                default:
                    _root.anchoredPosition = _to + new Vector2(SelectJitter(), 0f);
                    return CardFlightEvent.None;
            }
        }

        private CardFlightEvent ApplyMove()
        {
            float p = Mathf.Clamp01(_time / _moveDuration);
            _root.anchoredPosition = Stepped(EasingHelper.OutCubic(p)) + new Vector2(SelectJitter(), 0f);
            if (p >= 1f)
            {
                _state = State.Idle;
            }
            return CardFlightEvent.None;
        }

        private CardFlightEvent ApplyEnter()
        {
            float t = _time - _delay;
            if (t < 0f)
            {
                SetAlpha(0f);
                return CardFlightEvent.None;
            }

            float p = Mathf.Clamp01(t / _enterDuration);
            if (p >= 1f)
            {
                _root.anchoredPosition = Stepped(1f);
                _root.localScale = _baseScale;
                SetAlpha(1f);
                _state = State.Idle;
                return CardFlightEvent.Entered;
            }

            _root.anchoredPosition =
                Stepped(EasingHelper.OutCubic(Mathf.Clamp01(p / 0.7f))) + new Vector2(p < 0.8f ? _jitterX : 0f, 0f);
            float open = p < 0.6f ? 0f : EasingHelper.OutCubic((p - 0.6f) / 0.4f);
            SetScale(Mathf.Lerp(0.5f, 1f, open), Mathf.Lerp(0.06f, 1f, open));
            SetAlpha(p < 0.7f ? _flicker : 1f);
            return CardFlightEvent.None;
        }

        // （実行なら発光）→ 横一線につぶれる → 線のまま飛ぶ
        private CardFlightEvent ApplyExit()
        {
            float t = _time - _delay;
            if (t < 0f) return CardFlightEvent.None;

            float flashTime = _withFlash ? _executeFlashDuration : 0f;
            float collapseEnd = flashTime + _collapseDuration;
            if (t < flashTime)
            {
                ApplyExecuteFlash(t / flashTime);
                return CardFlightEvent.None;
            }
            if (t < collapseEnd)
            {
                ApplyCollapse((t - flashTime) / _collapseDuration);
                return CardFlightEvent.None;
            }

            ApplyTravel(Mathf.Clamp01((t - collapseEnd) / _travelDuration));
            if (t < collapseEnd + _travelDuration) return CardFlightEvent.None;
            _state = State.Idle;
            return CardFlightEvent.Exited;
        }

        private void ApplyExecuteFlash(float f)
        {
            SetGraphicAlpha(_flash, 1f - f * 0.6f);
            _root.localScale = _baseScale * Mathf.Lerp(1f, ExecuteSwell, EasingHelper.OutCubic(f));
            _root.anchoredPosition = _from;
        }

        private void ApplyCollapse(float c)
        {
            float swell = _withFlash ? ExecuteSwell : 1f;
            SetGraphicAlpha(_flash, _withFlash ? 0.4f * (1f - c) : 0f);
            SetScale(swell * Mathf.Lerp(1f, 1.3f, c), swell * Mathf.Lerp(1f, 0.05f, EasingHelper.InQuad(c)));
            _root.anchoredPosition = _from + new Vector2(_jitterX, 0f);
            SetAlpha(_flicker);
        }

        private void ApplyTravel(float m)
        {
            float swell = _withFlash ? ExecuteSwell : 1f;
            SetGraphicAlpha(_flash, 0f);
            _root.anchoredPosition = Stepped(EasingHelper.InQuad(m));
            SetScale(swell * Mathf.Lerp(1.3f, 0.2f, m), swell * 0.05f);
            SetAlpha(1f - m);
        }

        private void ApplySelectGlow(float time)
        {
            if (_selectGlow == null) return;
            if (!_isSelected || _state == State.Exiting)
            {
                SetGraphicAlpha(_selectGlow, 0f);
                return;
            }
            float alpha = IsSelectGlitching ? _flicker : _glowPulse.Evaluate(time);
            _selectGlow.color = ColorHelper.WithAlpha(_selectColor, alpha);
        }

        private float SelectJitter() => IsSelectGlitching ? _jitterX * 0.6f : 0f;

        private Vector2 Stepped(float t) => PixelSnapHelper.SteppedLerp(_from, _to, t, _step);

        private void SetScale(float x, float y)
        {
            _root.localScale = new Vector3(_baseScale.x * x, _baseScale.y * y, _baseScale.z);
        }

        private void SetAlpha(float alpha)
        {
            if (_canvasGroup != null)
            {
                _canvasGroup.alpha = alpha;
            }
        }

        private void SetGraphicAlpha(Graphic graphic, float alpha)
        {
            if (graphic == null) return;
            graphic.color = ColorHelper.WithAlpha(graphic.color, alpha);
        }
    }
}
