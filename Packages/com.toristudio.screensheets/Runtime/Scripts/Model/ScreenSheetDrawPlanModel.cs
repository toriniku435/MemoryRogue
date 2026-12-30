using System;
using System.Collections.Generic;

namespace ToriStudio.ScreenSheets
{
    /// <summary>
    /// 毎フレームの描画計画（どの範囲をポストプロセスの前と後に描き、どこでぼかすか）。シートの設定から作る純粋な計算で、毎フレームごみを出さない。
    /// </summary>
    internal sealed class ScreenSheetDrawPlanModel
    {
        internal ScreenSheetDrawPass BeforePostProcess { get; } = new ScreenSheetDrawPass();
        internal ScreenSheetDrawPass AfterPostProcess { get; } = new ScreenSheetDrawPass();

        internal int StartSheet { get; private set; } = ScreenSheetConstant.NoIndex;
        internal int PostProcessSheet { get; private set; } = ScreenSheetConstant.NoIndex;
        internal int BlurSheet { get; private set; } = ScreenSheetConstant.NoIndex;

        // sheets: 番号を持つシート、下から順
        // runtimeValues: 描く位置ごとの SortingLayer の値（SortingLayerTable.RuntimeValues）
        // untilLayerOf: シートのポストプロセスをかける最後の層の番号（上書きか既定。負なら最後の層まで）
        internal void Rebuild(
            IReadOnlyList<IScreenSheetEntry> sheets,
            SheetLayout layout,
            IReadOnlyList<short> runtimeValues,
            Func<ScreenSheetOptions, int> untilLayerOf)
        {
            Clear();
            if (layout.LayerCount <= 0 || layout.MaxSheetCount <= 0) return;
            int count = Math.Min(sheets.Count, layout.MaxSheetCount);
            if (count == 0) return;

            StartSheet = FindStart(sheets, count);
            PostProcessSheet = FindTop(sheets, count, StartSheet, options => options.PostProcess);
            BlurSheet = FindTop(sheets, count, StartSheet, options => options.BlurBehind);
            int blurPass = BlurPassSheet(sheets, StartSheet, BlurSheet);

            int first = layout.Position(StartSheet, 0);
            int last = layout.LastPositionOf(count - 1);
            int boundary = PostProcessBoundary(sheets, layout, first, PostProcessSheet, untilLayerOf);

            if (blurPass < 0)
            {
                AddDraw(first, last, boundary, runtimeValues);
                return;
            }

            int blurPosition = layout.Position(blurPass, 0);
            AddDraw(first, blurPosition - 1, boundary, runtimeValues);
            AddBlur(PostProcessSheet, blurPass);
            AddDraw(blurPosition, last, boundary, runtimeValues);
        }

        // 起動時のウォームアップ用。ぼかしを1回通してから、すべてを描く（シェーダーを読み込ませるため）
        internal void RebuildForWarmup(SheetLayout layout, IReadOnlyList<short> runtimeValues)
        {
            Clear();
            BeforePostProcess.AddBlur();
            TryAddDraw(BeforePostProcess, 0, layout.LastPosition, runtimeValues);
        }

        private void Clear()
        {
            BeforePostProcess.Clear();
            AfterPostProcess.Clear();
            StartSheet = ScreenSheetConstant.NoIndex;
            PostProcessSheet = ScreenSheetConstant.NoIndex;
            BlurSheet = ScreenSheetConstant.NoIndex;
        }

        private int FindStart(IReadOnlyList<IScreenSheetEntry> sheets, int count)
        {
            for (int i = count - 1; i >= 0; i--)
            {
                if (sheets[i].Options.SkipBehind) return i;
            }
            return 0;
        }

        private int FindTop(
            IReadOnlyList<IScreenSheetEntry> sheets,
            int count,
            int start,
            Func<ScreenSheetOptions, bool> predicate)
        {
            for (int i = count - 1; i >= start; i--)
            {
                if (predicate.Invoke(sheets[i].Options)) return i;
            }
            return ScreenSheetConstant.NoIndex;
        }

        private int BlurPassSheet(IReadOnlyList<IScreenSheetEntry> sheets, int start, int blurTarget)
        {
            if (blurTarget == start && sheets[start].Options.SkipBehind) return ScreenSheetConstant.NoIndex;
            return blurTarget;
        }

        private int PostProcessBoundary(
            IReadOnlyList<IScreenSheetEntry> sheets,
            SheetLayout layout,
            int first,
            int postProcess,
            Func<ScreenSheetOptions, int> untilLayerOf)
        {
            if (postProcess < 0) return first - 1;
            int until = untilLayerOf.Invoke(sheets[postProcess].Options);
            return layout.Position(postProcess, UntilLayer(until, layout));
        }

        private void AddDraw(int from, int to, int boundary, IReadOnlyList<short> runtimeValues)
        {
            if (from > to) return;
            if (from <= boundary)
            {
                TryAddDraw(BeforePostProcess, from, Math.Min(to, boundary), runtimeValues);
            }
            if (to > boundary)
            {
                TryAddDraw(AfterPostProcess, Math.Max(from, boundary + 1), to, runtimeValues);
            }
        }

        private void TryAddDraw(ScreenSheetDrawPass pass, int from, int to, IReadOnlyList<short> runtimeValues)
        {
            if (from < 0 || to >= runtimeValues.Count) return;
            pass.AddRange(new ScreenSheetDrawRange(runtimeValues[from], runtimeValues[to]));
        }

        private void AddBlur(int postProcess, int blurPass)
        {
            if (postProcess >= 0 && blurPass <= postProcess)
            {
                BeforePostProcess.AddBlur();
            }
            else
            {
                AfterPostProcess.AddBlur();
            }
        }

        private int UntilLayer(int until, SheetLayout layout)
        {
            if (until < 0 || until > layout.LastLayer) return layout.LastLayer;
            return until;
        }
    }
}
