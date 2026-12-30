using System;
using UnityEngine;

namespace ToriStudio.MemoryRogue.Foundation.VisualMotion
{
    /// <summary>
    /// HP が変わったユニットの揺れと色のフラッシュ。揺れは被弾だけ、フラッシュは被弾・回復の両方。
    /// 色を掛ける先（動く見た目か画像か）は View が選ぶので、ここは今の色を返すだけ。
    /// </summary>
    [Serializable]
    public sealed class UnitHitMotion
    {
        [SerializeField] private RectTransform _shakeTarget;
        [SerializeField] private float _shakeStrength = 14f;
        [SerializeField][Min(0.01f)] private float _shakeDuration = 0.3f;
        // 色は絵に掛け算されるので、色味を乗せると絵によっては濁る。被弾は透明度の点滅にしておく
        [SerializeField] private Color _damageFlashColor = new Color(1f, 1f, 1f, 0.3f);
        [SerializeField] private Color _healFlashColor = new Color(0.6f, 1f, 0.85f, 1f);
        [SerializeField][Min(0.01f)] private float _flashDuration = 0.25f;

        [NonSerialized] private Vector2 _shakeOrigin;
        [NonSerialized] private float _shakeTimeLeft;
        [NonSerialized] private Color _flashColor;
        [NonSerialized] private float _flashTimeLeft;

        public bool IsFlashing => _flashTimeLeft > 0f;
        public Color FlashColor => _flashColor;

        public void Initialize()
        {
            if (_shakeTarget != null)
            {
                _shakeOrigin = _shakeTarget.anchoredPosition;
            }
        }

        public void Play(bool isDamage, bool flash)
        {
            if (isDamage)
            {
                _shakeTimeLeft = _shakeDuration;
            }
            if (!flash) return;
            _flashColor = isDamage ? _damageFlashColor : _healFlashColor;
            _flashTimeLeft = _flashDuration;
        }

        public void TickShake(float deltaTime)
        {
            if (_shakeTarget == null || _shakeTimeLeft <= 0f) return;
            _shakeTimeLeft -= deltaTime;
            float power = Mathf.Clamp01(_shakeTimeLeft / _shakeDuration) * _shakeStrength;
            _shakeTarget.anchoredPosition = _shakeTimeLeft > 0f ? _shakeOrigin + GlitchHelper.Shake(power) : _shakeOrigin;
        }

        public bool TickFlash(float deltaTime, Color baseColor, out Color color)
        {
            color = baseColor;
            if (_flashTimeLeft <= 0f) return false;
            _flashTimeLeft -= deltaTime;
            color = Color.Lerp(baseColor, _flashColor, Mathf.Clamp01(_flashTimeLeft / _flashDuration));
            return true;
        }
    }
}
