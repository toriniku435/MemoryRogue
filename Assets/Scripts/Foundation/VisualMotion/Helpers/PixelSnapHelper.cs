using UnityEngine;

namespace ToriStudio.MemoryRogue.Foundation.VisualMotion
{
    /// <summary>
    /// 動きをピクセルの格子に吸着させる。移動中はカクカクと進み、
    /// 格子は行き先を原点に取るので、最後は必ず行き先ぴったりに着く（step が 0 以下なら吸着しない）。
    /// </summary>
    public static class PixelSnapHelper
    {
        public static float Snap(float value, float step)
        {
            if (step <= 0f) return value;
            return Mathf.Round(value / step) * step;
        }

        public static Vector2 Snap(Vector2 value, float step)
        {
            return new Vector2(Snap(value.x, step), Snap(value.y, step));
        }

        public static float SnapToward(float value, float to, float step)
        {
            return to + Snap(value - to, step);
        }

        public static Vector2 SnapToward(Vector2 value, Vector2 to, float step)
        {
            return to + Snap(value - to, step);
        }

        public static float SteppedLerp(float from, float to, float t, float step)
        {
            float value = Mathf.LerpUnclamped(from, to, t);
            if (t >= 1f) return value;
            return SnapToward(value, to, step);
        }

        public static Vector2 SteppedLerp(Vector2 from, Vector2 to, float t, float step)
        {
            var position = Vector2.LerpUnclamped(from, to, t);
            if (t >= 1f) return position;
            return SnapToward(position, to, step);
        }
    }
}
