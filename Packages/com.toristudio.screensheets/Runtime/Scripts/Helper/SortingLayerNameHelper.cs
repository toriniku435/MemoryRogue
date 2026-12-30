namespace ToriStudio.ScreenSheets
{
    /// <summary>
    /// SortingLayer の名前の決まり（ランタイムレイヤーは Runtime_&lt;テンプレート&gt;_&lt;番号&gt;）。Tags and Layers の定義順が描く順で、クリックの優先順でもある。
    /// テンプレートは最初のランタイムレイヤーより下（描かれない）、ランタイムは番号順・層の順に並べる。
    /// </summary>
    internal static class SortingLayerNameHelper
    {
        private const string RuntimePrefix = "Runtime_";

        internal static string RuntimeName(
            string sheetLayerName,
            int sheetIndex) => $"{RuntimePrefix}{sheetLayerName}_{sheetIndex}";

        // ランタイムレイヤーの名前か（アセットに付けてはいけない）
        internal static bool IsRuntimeName(string name) => name != null && name.StartsWith(RuntimePrefix);
    }
}
