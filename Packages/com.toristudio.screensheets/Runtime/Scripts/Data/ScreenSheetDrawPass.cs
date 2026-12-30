using System.Collections.Generic;

namespace ToriStudio.ScreenSheets
{
    /// <summary>1つのパス（ポストプロセスの前か後）で描く範囲の並びと、ぼかしを挟む位置</summary>
    internal sealed class ScreenSheetDrawPass
    {
        private readonly List<ScreenSheetDrawRange> _ranges = new List<ScreenSheetDrawRange>();

        internal IReadOnlyList<ScreenSheetDrawRange> Ranges => _ranges;

        internal int BlurInsertRangeIndex { get; private set; } = ScreenSheetConstant.NoIndex;
        internal bool IsEmpty => _ranges.Count == 0;

        internal void AddRange(ScreenSheetDrawRange range) => _ranges.Add(range);

        internal void AddBlur() => BlurInsertRangeIndex = _ranges.Count;

        internal void Clear()
        {
            _ranges.Clear();
            BlurInsertRangeIndex = ScreenSheetConstant.NoIndex;
        }
    }
}
