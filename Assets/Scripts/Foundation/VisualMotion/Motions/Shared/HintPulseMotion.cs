using System;
using UnityEngine;
using UnityEngine.UI;

namespace ToriStudio.MemoryRogue.Foundation.VisualMotion
{
    /// <summary>
    /// 「クリックで次へ」のような案内の文字を脈打たせる。文字は View も書き換えるので、参照は Bind で受け取る。
    /// </summary>
    [Serializable]
    public sealed class HintPulseMotion
    {
        [SerializeField] private PulseSettings _pulse = new PulseSettings(PulseShape.Bounce, 3f, 0.55f);

        [NonSerialized] private Graphic _target;
        [NonSerialized] private float _time;

        public HintPulseMotion()
        {
        }

        public HintPulseMotion(PulseSettings pulse)
        {
            _pulse = pulse;
        }

        public void Bind(Graphic target)
        {
            _target = target;
        }

        public void Restart()
        {
            _time = 0f;
            _target.color = ColorHelper.WithAlpha(_target.color, 1f);
        }

        // isPulsing が false の間は、時間だけ進めて普通の濃さで見せる
        public void Tick(float deltaTime, bool isPulsing = true)
        {
            _time += deltaTime;
            _target.color = ColorHelper.WithAlpha(_target.color, isPulsing ? _pulse.Evaluate(_time) : 1f);
        }
    }
}
