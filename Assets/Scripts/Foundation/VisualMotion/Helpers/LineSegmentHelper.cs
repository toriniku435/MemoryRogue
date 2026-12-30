using UnityEngine;

namespace ToriStudio.MemoryRogue.Foundation.VisualMotion
{
    /// <summary>
    /// 横向きの細長い画像を、2点を結ぶ線として置くための計算（中心・長さ・傾き）。
    /// </summary>
    public static class LineSegmentHelper
    {
        // angle は度
        public static void Between(Vector2 from, Vector2 to, out Vector2 center, out float length, out float angle)
        {
            var delta = to - from;
            center = (from + to) * 0.5f;
            length = delta.magnitude;
            angle = Mathf.Atan2(delta.y, delta.x) * Mathf.Rad2Deg;
        }
    }
}
