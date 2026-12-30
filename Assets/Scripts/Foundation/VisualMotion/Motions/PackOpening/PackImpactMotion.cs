using System;
using UnityEngine;
using UnityEngine.UI;

namespace ToriStudio.MemoryRogue.Foundation.VisualMotion
{
    /// <summary>
    /// 開封演出の衝撃：画面の揺れ、閃光、粒。Hit で強め、Tick で時間とともに収まる。
    /// 揺れと閃光の残りはこのクラスが持つ（保存はしない）。
    /// </summary>
    [Serializable]
    public sealed class PackImpactMotion
    {
        [SerializeField] private RectTransform _shakeTarget;
        [SerializeField] private Image _flash;
        [SerializeField] private ParticleSystem _burst;
        [SerializeField][Min(0f)] private float _shakeDistance = 14f;
        [SerializeField][Min(0f)] private float _shakeDecay = 3f;
        [SerializeField][Min(0f)] private float _flashDecay = 3.5f;

        [NonSerialized] private float _shake;
        [NonSerialized] private float _flashAlpha;

        public void Reset()
        {
            _shake = 0f;
            _flashAlpha = 0f;
        }

        public void Hit(float flash, float shake)
        {
            _flashAlpha = Mathf.Max(_flashAlpha, flash * 0.6f);
            _shake = Mathf.Max(_shake, shake);
        }

        public void BurstOnPromote(Color color, int tier)
        {
            Emit(color, 20 + tier * 25);
        }

        public void BurstOnRelease(Color color, int tier)
        {
            Emit(color, 40 + tier * 50);
        }

        public void ClearBurst()
        {
            if (_burst != null)
            {
                _burst.Clear();
            }
        }

        public void Tick(float deltaTime)
        {
            _shake = Mathf.Max(0f, _shake - deltaTime * _shakeDecay);
            _flashAlpha = Mathf.Max(0f, _flashAlpha - deltaTime * _flashDecay);
        }

        public void Apply(Color color)
        {
            if (_shakeTarget != null)
            {
                _shakeTarget.anchoredPosition = _shake > 0f ? GlitchHelper.Shake(_shake * _shakeDistance) : Vector2.zero;
            }
            if (_flash != null)
            {
                _flash.color = ColorHelper.WithAlpha(color, _flashAlpha);
            }
        }

        private void Emit(Color color, int count)
        {
            if (_burst == null) return;
            var emit = new ParticleSystem.EmitParams { startColor = color };
            _burst.Emit(emit, count);
        }
    }
}
