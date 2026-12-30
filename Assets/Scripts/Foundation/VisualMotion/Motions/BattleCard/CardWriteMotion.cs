using System;
using UnityEngine;
using UnityEngine.UI;

namespace ToriStudio.MemoryRogue.Foundation.VisualMotion
{
    /// <summary>
    /// 実行リストへ命令を書き込む演出。差し込みは押し込み → 走査線 → 発光、書き換えは走査線と発光だけ。
    /// 位置は Presenter が決めるので、anchoredPosition には触らない。
    /// </summary>
    [Serializable]
    public sealed class CardWriteMotion
    {
        // 押し込みが終わり切る少し前から走査線を走らせる
        private const float ScanStartRate = 0.6f;

        [SerializeField] private RectTransform _scaleTarget;
        [SerializeField] private CanvasGroup _canvasGroup;
        [SerializeField] private RectTransform _scanBar;
        [SerializeField] private Graphic _flash;

        [SerializeField][Min(0.01f)] private float _insertDuration = 0.14f;
        [SerializeField] private float _insertScale = 1.3f;
        [SerializeField][Min(0.01f)] private float _scanDuration = 0.26f;
        [SerializeField][Min(0.01f)] private float _flashDuration = 0.35f;
        [SerializeField] private Color _flashColor = new Color(0f, 0.94f, 1f, 1f);

        [NonSerialized] private bool _isInitialized;
        [NonSerialized] private Vector3 _baseScale;
        [NonSerialized] private bool _isPlaying;
        [NonSerialized] private bool _withInsert;
        [NonSerialized] private float _elapsed;

        public void Play(bool withInsert)
        {
            EnsureInitialized();
            _withInsert = withInsert;
            _elapsed = 0f;
            _isPlaying = true;
            Apply();
        }

        // 途中の状態を残さずに止める
        public void Stop()
        {
            EnsureInitialized();
            _isPlaying = false;
            ResetVisuals();
        }

        public void Tick(float deltaTime)
        {
            if (!_isPlaying) return;
            _elapsed += deltaTime;
            Apply();
        }

        private void EnsureInitialized()
        {
            if (_isInitialized) return;
            _isInitialized = true;
            _baseScale = _scaleTarget != null ? _scaleTarget.localScale : Vector3.one;
        }

        private void Apply()
        {
            float scanStart = (_withInsert ? _insertDuration : 0f) * ScanStartRate;
            float flashStart = scanStart + _scanDuration;

            if (_withInsert)
            {
                float p = Mathf.Clamp01(_elapsed / _insertDuration);
                if (_scaleTarget != null)
                {
                    _scaleTarget.localScale = _baseScale * Mathf.Lerp(_insertScale, 1f, EasingHelper.OutCubic(p));
                }
                if (_canvasGroup != null)
                {
                    _canvasGroup.alpha = p;
                }
            }

            if (_scanBar != null)
            {
                float s = (_elapsed - scanStart) / _scanDuration;
                bool visible = s >= 0f && s <= 1f;
                _scanBar.gameObject.SetActive(visible);
                if (visible)
                {
                    float height = ((RectTransform)_scanBar.parent).rect.height;
                    _scanBar.anchoredPosition = new Vector2(_scanBar.anchoredPosition.x, -height * s);
                }
            }

            if (_flash != null)
            {
                float f = (_elapsed - flashStart) / _flashDuration;
                SetFlashAlpha(f >= 0f && f <= 1f ? 1f - f : 0f);
            }

            if (_elapsed < flashStart + _flashDuration) return;
            _isPlaying = false;
            ResetVisuals();
        }

        private void ResetVisuals()
        {
            if (_scaleTarget != null)
            {
                _scaleTarget.localScale = _baseScale;
            }
            if (_canvasGroup != null)
            {
                _canvasGroup.alpha = 1f;
            }
            if (_scanBar != null)
            {
                _scanBar.gameObject.SetActive(false);
            }
            if (_flash != null)
            {
                SetFlashAlpha(0f);
            }
        }

        private void SetFlashAlpha(float alpha)
        {
            var color = _flashColor;
            color.a = alpha;
            _flash.color = color;
        }
    }
}
