using System;
using UnityEngine;
using UnityEngine.UI;

namespace ToriStudio.MemoryRogue.Foundation.VisualMotion
{
    /// <summary>
    /// 浮かび上がって消える数字: 最初に速く上がって後半ゆっくり、出た直後に一瞬大きくなり、後半 40% で薄れる。
    /// 文字は View が書き換えるので、参照は Bind で受け取る。
    /// </summary>
    [Serializable]
    public sealed class FloatingNumberMotion
    {
        private const float FadeStart = 0.6f;

        [SerializeField][Min(0.01f)] private float _duration = 0.9f;
        [SerializeField] private float _riseDistance = 90f;
        [SerializeField] private AnimationCurve _scaleCurve = new AnimationCurve(
            new Keyframe(0f, 0.4f),
            new Keyframe(0.15f, 1.3f),
            new Keyframe(0.3f, 1f),
            new Keyframe(1f, 1f));

        [NonSerialized] private RectTransform _root;
        [NonSerialized] private Graphic _text;
        [NonSerialized] private Graphic _causeText;
        [NonSerialized] private CanvasGroup _causeTag;
        [NonSerialized] private Vector2 _startPosition;
        [NonSerialized] private Color _color;
        [NonSerialized] private float _elapsed;

        public void Bind(RectTransform root, Graphic text, Graphic causeText, CanvasGroup causeTag)
        {
            _root = root;
            _text = text;
            _causeText = causeText;
            _causeTag = causeTag;
        }

        public void Start(Color color, Vector2 startPosition)
        {
            _color = color;
            _startPosition = startPosition;
            _elapsed = 0f;
            Apply(0f);
        }

        public bool Tick(float deltaTime)
        {
            _elapsed += deltaTime;
            float t = Mathf.Clamp01(_elapsed / _duration);
            Apply(t);
            return t >= 1f;
        }

        public static float EvaluateAlpha(float t)
        {
            return t < FadeStart ? 1f : 1f - (t - FadeStart) / (1f - FadeStart);
        }

        private void Apply(float t)
        {
            _root.anchoredPosition = _startPosition + Vector2.up * (_riseDistance * EasingHelper.OutQuad(t));
            _root.localScale = Vector3.one * _scaleCurve.Evaluate(t);

            float alpha = EvaluateAlpha(t);
            var color = _color;
            color.a = alpha;
            _text.color = color;
            if (_causeText != null)
            {
                var causeColor = _color;
                causeColor.a = 1f;
                _causeText.color = causeColor;
            }
            if (_causeTag != null)
            {
                _causeTag.alpha = alpha;
            }
        }
    }
}
