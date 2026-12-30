using UnityEngine;

namespace ToriStudio.MemoryRogue.Foundation.VisualMotion
{
    /// <summary>
    /// 演出が1フレームで進める時間。unscaledDeltaTime には上限が無いので、
    /// 引っかかりや Editor の非フォーカスで長いフレームが来ても、演出を丸ごと飛ばさないよう切り詰める。
    /// </summary>
    public static class MotionTimeHelper
    {
        public const float MaxFrameTime = 1f / 15f;

        public static float Cap(float deltaTime, float maxFrameTime = MaxFrameTime)
        {
            return Mathf.Min(deltaTime, maxFrameTime);
        }
    }
}
