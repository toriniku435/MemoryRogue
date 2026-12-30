using System;
using UnityEngine;

namespace ToriStudio.MemoryRogue.Foundation.VisualMotion
{
    /// <summary>
    /// ドット単位で往復する揺れ（カーソルや印の上下・左右）。center ± amplitude を speed（ラジアン毎秒）で往復し、step の幅にそろえる。
    /// </summary>
    [Serializable]
    public sealed class SwingSettings
    {
        [SerializeField] private float _center;
        [SerializeField] private float _amplitude = 6f;
        [SerializeField][Min(0f)] private float _speed = 6f;
        [SerializeField][Min(1f)] private float _step = 2f;

        public SwingSettings()
        {
        }

        public SwingSettings(float center, float amplitude, float speed, float step)
        {
            _center = center;
            _amplitude = amplitude;
            _speed = speed;
            _step = step;
        }

        public float Evaluate(float time)
        {
            return PixelSnapHelper.Snap(_center + Mathf.Sin(time * _speed) * _amplitude, _step);
        }
    }
}
