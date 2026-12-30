namespace ToriStudio.ScreenSheets
{
    /// <summary>一度に描く SortingLayer の範囲。両端の値だけなので、間に何があっても定義順どおりに描かれる</summary>
    internal readonly struct ScreenSheetDrawRange
    {
        internal readonly short Lower;
        internal readonly short Upper;

        internal ScreenSheetDrawRange(short lower, short upper)
        {
            Lower = lower;
            Upper = upper;
        }

        public override string ToString() => $"Draw({Lower}..{Upper})";
    }
}
