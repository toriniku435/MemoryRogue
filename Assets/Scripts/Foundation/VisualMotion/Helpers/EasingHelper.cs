namespace ToriStudio.MemoryRogue.Foundation.VisualMotion
{
    /// <summary>
    /// 演出で使うイージング曲線。t は 0〜1 を渡す（範囲外はそのまま計算する）。
    /// </summary>
    public static class EasingHelper
    {
        public static float OutQuad(float t)
        {
            return 1f - (1f - t) * (1f - t);
        }

        public static float OutCubic(float t)
        {
            return 1f - (1f - t) * (1f - t) * (1f - t);
        }

        public static float InQuad(float t)
        {
            return t * t;
        }

        public static float SmoothStep(float t)
        {
            return t * t * (3f - 2f * t);
        }
    }
}
