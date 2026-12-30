namespace ToriStudio.ScreenSheets
{
    /// <summary>
    /// ランタイムレイヤーの位置（シート番号 × 層の数 ＋ 層の番号）を数える純粋な計算。
    /// 描画計画はこの位置で考え、SortingLayer の値へは SortingLayerTable が直す。
    /// </summary>
    internal readonly struct SheetLayout
    {
        internal readonly int LayerCount;

        // 同時に番号を持てるシートの数（番号 0..MaxSheetCount-1）
        internal readonly int MaxSheetCount;

        internal int RuntimeCount => LayerCount * MaxSheetCount;

        internal int LastLayer => LayerCount - 1;

        internal int LastPosition => LastPositionOf(MaxSheetCount - 1);

        internal SheetLayout(int layerCount, int maxSheetCount)
        {
            LayerCount = layerCount;
            MaxSheetCount = maxSheetCount;
        }

        internal int Position(int sheetIndex, int layer) => sheetIndex * LayerCount + layer;

        internal int LastPositionOf(int sheetIndex) => Position(sheetIndex, LastLayer);
    }
}
