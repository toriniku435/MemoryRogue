using System;
using UnityEngine;
using UnityEngine.UI;

namespace ToriStudio.MemoryRogue.Foundation.VisualMotion
{
    /// <summary>
    /// チュートリアルの画面の演出: 吹き出しが線から開くことと、強調する枠の明滅。
    /// 暗くする板や吹き出しをどこに置くかは演出ではないので、View（TutorialOverlayView）が決める。
    /// </summary>
    [Serializable]
    public sealed class TutorialOverlayMotion
    {
        [SerializeField] private Graphic _frameGraphic;
        [SerializeField] private LineOpenMotion _bubbleOpen = new LineOpenMotion(0.1f, 0.05f);
        [SerializeField] private PulseSettings _framePulse = new PulseSettings(PulseShape.Bounce, 3f, 0.6f);

        public void Bind(RectTransform bubble)
        {
            _bubbleOpen.Bind(bubble);
        }

        public void OpenBubble()
        {
            _bubbleOpen.Open();
        }

        // 時間は止めても進むもの（Time.unscaled〜）を渡す
        public void Tick(float deltaTime, float time)
        {
            _bubbleOpen.Tick(MotionTimeHelper.Cap(deltaTime, 0.05f));
            if (_frameGraphic == null) return;
            var color = _frameGraphic.color;
            color.a = EvaluateFrameAlpha(time);
            _frameGraphic.color = color;
        }

        public float EvaluateFrameAlpha(float time)
        {
            return _framePulse.Evaluate(time);
        }
    }
}
