using System;
using UnityEngine;

namespace ToriStudio.MemoryRogue.Foundation.VisualMotion
{
    /// <summary>
    /// 繰り返す明滅の調整値。min〜1 を、speed（ラジアン毎秒）の速さで shape の形に往復する。
    /// </summary>
    [Serializable]
    public sealed class PulseSettings
    {
        [SerializeField] private PulseShape _shape = PulseShape.Wave;
        [SerializeField][Min(0f)] private float _speed = 3f;
        [SerializeField][Range(0f, 1f)] private float _min = 0.55f;

        public PulseSettings()
        {
        }

        public PulseSettings(PulseShape shape, float speed, float min)
        {
            _shape = shape;
            _speed = speed;
            _min = min;
        }

        public float Evaluate(float time)
        {
            float wave = _shape == PulseShape.Bounce ? PulseHelper.Bounce01(
                time,
                _speed) : PulseHelper.Wave01(time, _speed);
            return Mathf.Lerp(_min, 1f, wave);
        }
    }
}
