using System;
using UnityEngine;

namespace ToriStudio.MemoryRogue.Foundation.VisualMotion
{
    /// <summary>
    /// 値が上がったときなどに、一度だけ大きくしてから元へ戻す。
    /// </summary>
    [Serializable]
    public sealed class ScalePulseMotion
    {
        [SerializeField] private RectTransform _target;
        [SerializeField][Min(0.01f)] private float _duration = 0.25f;
        [SerializeField] private float _scale = 1.3f;

        [NonSerialized] private float _time = -1f;

        public void Play()
        {
            _time = 0f;
        }

        public void Tick(float deltaTime)
        {
            if (_time < 0f || _target == null) return;
            _time += deltaTime;
            float p = Mathf.Clamp01(_time / _duration);
            float scale = Evaluate(p);
            _target.localScale = new Vector3(scale, scale, 1f);
            if (p >= 1f)
            {
                _time = -1f;
            }
        }

        public float Evaluate(float progress)
        {
            return Mathf.Lerp(_scale, 1f, EasingHelper.OutQuad(progress));
        }
    }
}
