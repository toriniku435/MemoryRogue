using System;
using UnityEngine;

namespace ToriStudio.MemoryRogue.Foundation.VisualMotion
{
    /// <summary>
    /// グリッチの明滅の調整値。呼ぶたびに、chance の確率で暗くなる。
    /// </summary>
    [Serializable]
    public sealed class FlickerSettings
    {
        [SerializeField][Range(0f, 1f)] private float _chance = 0.35f;
        [SerializeField][Range(0f, 1f)] private float _dimAlpha = 0.3f;

        public FlickerSettings()
        {
        }

        public FlickerSettings(float chance, float dimAlpha)
        {
            _chance = chance;
            _dimAlpha = dimAlpha;
        }

        public float Evaluate(MotionRandom random = null)
        {
            return GlitchHelper.Flicker(_chance, _dimAlpha, random);
        }
    }
}
