using UnityEngine;

namespace ToriStudio.MemoryRogue.Foundation.VisualMotion
{
    /// <summary>
    /// 開封演出の読み込みの進み方。最後の方ほどゆっくり進め、期待が膨らむ間を作る。
    /// </summary>
    public static class PackOpeningPacingHelper
    {
        public static float LoadProgress(float time01)
        {
            return Mathf.Lerp(EasingHelper.OutCubic(time01), time01, 0.35f);
        }
    }
}
