using System;
using UnityEngine;

namespace ToriStudio.MemoryRogue.Foundation.VisualMotion
{
    /// <summary>
    /// ブラウン管のように横一線から開き、横一線へ潰れて閉じる（パネル・吹き出し・印に共通）。開く間だけちらつかせられる。
    /// 対象は View も動かす（位置合わせなど）ので、参照は View が持って Bind で渡す。表示の切り替えは View の仕事。
    /// </summary>
    [Serializable]
    public sealed class LineOpenMotion
    {
        private const float FlickerRate = 40f;

        [SerializeField][Min(0.01f)] private float _openDuration = 0.12f;
        [SerializeField][Min(0.01f)] private float _closeDuration = 0.12f;
        // 0 だと線が見えない
        [SerializeField][Range(0f, 1f)] private float _lineScale = 0.05f;
        // 1 ならちらつかない。CanvasGroup を渡したときだけ
        [SerializeField][Range(0f, 1f)] private float _flickerAlpha = 1f;

        [NonSerialized] private RectTransform _target;
        [NonSerialized] private CanvasGroup _group;
        [NonSerialized] private float _progress = 1f;
        [NonSerialized] private int _direction;
        [NonSerialized] private float _time;

        public bool IsClosing => _direction < 0;
        public bool IsFullyOpen => _direction == 0 && _progress >= 1f;

        public LineOpenMotion()
        {
        }

        public LineOpenMotion(float openDuration, float lineScale, float flickerAlpha = 1f, float closeDuration = 0.12f)
        {
            _openDuration = openDuration;
            _closeDuration = closeDuration;
            _lineScale = lineScale;
            _flickerAlpha = flickerAlpha;
        }

        public void Bind(RectTransform target, CanvasGroup group = null)
        {
            _target = target;
            _group = group;
        }

        public void Open()
        {
            _progress = 0f;
            _direction = 1;
            _time = 0f;
            Apply();
        }

        public void Close()
        {
            _direction = -1;
        }

        public bool Tick(float deltaTime)
        {
            if (_direction == 0) return false;

            _time += deltaTime;
            float duration = _direction > 0 ? _openDuration : _closeDuration;
            _progress = Mathf.Clamp01(_progress + _direction * deltaTime / duration);
            bool closed = _direction < 0 && _progress <= 0f;
            if (_progress >= 1f || closed)
            {
                _direction = 0;
            }
            Apply();
            return closed;
        }

        public float EvaluateScaleY(float progress)
        {
            return CrtLineHelper.OpenScale(progress, _lineScale);
        }

        public float EvaluateAlpha(float progress, bool isOpening, float time)
        {
            if (progress <= 0f && !isOpening) return 0f;
            if (!isOpening || progress >= 1f) return 1f;
            return PulseHelper.Blink(time, FlickerRate) ? _flickerAlpha : 1f;
        }

        private void Apply()
        {
            if (_target != null)
            {
                _target.localScale = new Vector3(1f, EvaluateScaleY(_progress), 1f);
            }
            if (_group != null)
            {
                _group.alpha = EvaluateAlpha(_progress, _direction > 0, _time);
            }
        }
    }
}
