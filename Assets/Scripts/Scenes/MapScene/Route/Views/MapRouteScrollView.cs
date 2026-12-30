using System;
using UnityEngine;
using ToriStudio.Framework2D.VContainer;
using ToriStudio.MemoryRogue.Foundation.VisualMotion;

namespace ToriStudio.MemoryRogue.MapScene.Route
{
    /// <summary>
    /// マップの経路を横へずらし、ページ送りを流す（動きは RouteScrollMotion）。流し終えたら呼んだ側へ知らせる。
    /// どこへずらすかは Presenter が決める。
    /// </summary>
    public sealed class MapRouteScrollView : ManagedComponentBase
    {
        [SerializeField] private RouteScrollMotion _motion = new RouteScrollMotion();

        private Action _onFinished;

        public bool IsPlaying => _motion.IsPlaying;

        protected override void OnInitialize()
        {
        }

        protected override void OnUpdate()
        {
            if (!_motion.Tick(MotionTimeHelper.Cap(Time.unscaledDeltaTime))) return;

            var callback = _onFinished;
            _onFinished = null;
            callback?.Invoke();
        }

        public void SetOffset(float offset)
        {
            _onFinished = null;
            _motion.SetOffset(offset);
        }

        public void PlayScroll(float from, float to, float duration, Action onFinished = null)
        {
            _onFinished = onFinished;
            _motion.Play(from, to, duration);
        }
    }
}
