using System;
using UnityEngine;

namespace ToriStudio.MemoryRogue.Foundation.VisualMotion
{
    /// <summary>
    /// 新しく入ってきた行などを、ちらつかせながら出す。
    /// </summary>
    [Serializable]
    public sealed class FlickerInMotion
    {
        [SerializeField] private FlickerInSettings _flicker = new FlickerInSettings();

        [NonSerialized] private CanvasGroup _target;
        [NonSerialized] private float _time;

        public FlickerInMotion()
        {
        }

        public FlickerInMotion(FlickerInSettings flicker)
        {
            _flicker = flicker;
        }

        // target が null なら、何もちらつかせない
        public void Play(CanvasGroup target)
        {
            _target = target;
            _time = 0f;
        }

        public void Tick(float deltaTime)
        {
            if (_target == null) return;

            _time += deltaTime;
            _target.alpha = _flicker.Evaluate(_time);
            if (_flicker.IsDone(_time))
            {
                _target = null;
            }
        }
    }
}
