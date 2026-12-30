using System;
using UnityEngine;

namespace ToriStudio.MemoryRogue.Foundation.VisualMotion
{
    /// <summary>
    /// ちらつきながら現れるときの透明度（新しく入ってきた行など）。duration の間、明滅しつつ 0 から 1 へ。
    /// </summary>
    [Serializable]
    public sealed class FlickerInSettings
    {
        [SerializeField][Min(0.01f)] private float _duration = 0.15f;
        [SerializeField][Min(0f)] private float _rate = 20f;
        [SerializeField][Range(0f, 1f)] private float _dimAlpha = 0.3f;

        public FlickerInSettings()
        {
        }

        public FlickerInSettings(float duration, float rate, float dimAlpha)
        {
            _duration = duration;
            _rate = rate;
            _dimAlpha = dimAlpha;
        }

        public bool IsDone(float time)
        {
            return time >= _duration;
        }

        public float Evaluate(float time)
        {
            float t = Mathf.Clamp01(time / _duration);
            if (t >= 1f) return 1f;
            return PulseHelper.Blink(time, _rate) ? _dimAlpha : t;
        }
    }
}
