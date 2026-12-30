using UnityEngine;
using ToriStudio.Framework2D.VContainer;
using ToriStudio.MemoryRogue.Foundation.VisualMotion;

namespace ToriStudio.MemoryRogue.TitleScene.Views
{
    /// <summary>
    /// タイトルロゴのグリッチ表示。数秒おきに短く揺らすだけで、揺れの計算は VisualMotion に任せる。
    /// </summary>
    public sealed class TitleLogoGlitchView : ManagedComponentBase
    {
        [SerializeField] private LogoGlitchMotion _motion = new LogoGlitchMotion();

        private bool _isPlaying;

        protected override void OnInitialize()
        {
            _motion.Initialize();
        }

        protected override void OnUpdate()
        {
            if (!_isPlaying) return;
            _motion.Tick(MotionTimeHelper.Cap(Time.unscaledDeltaTime));
        }

        public void Play()
        {
            _isPlaying = true;
            _motion.Start();
        }
    }
}
