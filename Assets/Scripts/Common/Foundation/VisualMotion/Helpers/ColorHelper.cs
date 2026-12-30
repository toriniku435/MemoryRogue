using UnityEngine;

namespace ToriStudio.MemoryRogue.Common.VisualMotion
{
    /// <summary>
    /// 演出で色を作るときの小さな計算。
    /// </summary>
    public static class ColorHelper
    {
        public static Color WithAlpha(Color color, float alpha)
        {
            color.a = alpha;
            return color;
        }
    }
}
