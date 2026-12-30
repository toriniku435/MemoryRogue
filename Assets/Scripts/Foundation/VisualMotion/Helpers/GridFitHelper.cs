using UnityEngine;

namespace ToriStudio.MemoryRogue.Foundation.VisualMotion
{
    /// <summary>
    /// 同じ大きさのものを枠の中に格子に並べる計算。いちばん大きく見える列数を選び、足りない行も中央に寄せる。
    /// 位置は枠の中心を原点とし、上の行から並べる。
    /// </summary>
    public static class GridFitHelper
    {
        // 1つも置けないほど狭ければ 0
        public static float FitScale(
            int count,
            Vector2 area,
            Vector2 itemSize,
            float spacing,
            float maxScale,
            out int columns)
        {
            columns = Mathf.Max(1, count);
            float best = 0f;
            for (int c = 1; c <= Mathf.Max(1, count); c++)
            {
                int rows = RowsOf(count, c);
                float scaleX = (area.x - (c - 1) * spacing) / (c * itemSize.x);
                float scaleY = (area.y - (rows - 1) * spacing) / (rows * itemSize.y);
                float scale = Mathf.Min(scaleX, scaleY, maxScale);
                if (scale > best)
                {
                    best = scale;
                    columns = c;
                }
            }
            return best;
        }

        // itemSize は縮めた後の大きさ
        public static Vector2 PositionOf(int index, int count, int columns, Vector2 itemSize, float spacing)
        {
            int row = index / columns;
            int column = index % columns;
            int inRow = Mathf.Min(columns, count - row * columns);

            float x = (column - (inRow - 1) / 2f) * (itemSize.x + spacing);
            float y = ((RowsOf(count, columns) - 1) / 2f - row) * (itemSize.y + spacing);
            return new Vector2(x, y);
        }

        private static int RowsOf(int count, int columns)
        {
            return Mathf.CeilToInt(count / (float)columns);
        }
    }
}
