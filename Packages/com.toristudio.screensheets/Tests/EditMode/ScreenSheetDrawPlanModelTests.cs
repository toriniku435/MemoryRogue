using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using NUnit.Framework;

namespace ToriStudio.ScreenSheets.Tests.EditMode
{
    /// <summary>
    /// 描画計画の位置は SheetLayout.Position（番号 * 層の数 + 層）。層が4つなら番号0: 0..3、番号1: 4..7、番号2: 8..11
    /// </summary>
    public sealed class ScreenSheetDrawPlanModelTests
    {
        // テストの層は4つ（Back, BackEffect, Front, FrontEffect に当たる 0..3）、シートは11枚まで
        private static readonly SheetLayout Layout = new SheetLayout(4, 11);

        // 位置をそのまま SortingLayer の値にした一覧
        private static readonly short[] RuntimeValues = Enumerable.Range(
            0,
            Layout.RuntimeCount).Select(i => (short)i).ToArray();

        [Test]
        public void NoSheets_DrawsNothing()
        {
            var plan = Plan();
            Assert.AreEqual("", Steps(plan, plan.BeforePostProcess));
            Assert.AreEqual("", Steps(plan, plan.AfterPostProcess));
            Assert.AreEqual(ScreenSheetConstant.NoIndex, plan.StartSheet);
        }

        /// <summary>
        /// 設定だけを持つシート（テスト用）。
        /// </summary>
        private sealed class FakeSheet : IScreenSheetEntry
        {
            public ScreenSheetOptions Options { get; }
            public bool IsDestroyed => false;

            public FakeSheet(ScreenSheetOptions options) => Options = options;

            public void OnIndexChanged(int index) { }
        }

        [Test]
        public void NoPostProcess_DrawsEverythingAfterPostProcess_InOneRange()
        {
            var plan = Plan(Sheet(), Sheet());
            Assert.AreEqual("", Steps(plan, plan.BeforePostProcess));
            Assert.AreEqual("Draw(0..7)", Steps(plan, plan.AfterPostProcess));
            Assert.AreEqual(ScreenSheetConstant.NoIndex, plan.PostProcessSheet);
        }

        [Test]
        public void PostProcess_SplitsAtItsUntilLayer()
        {
            var plan = Plan(Sheet(postProcess: true, until: 1), Sheet());
            Assert.AreEqual("Draw(0..1)", Steps(plan, plan.BeforePostProcess));
            Assert.AreEqual("Draw(2..7)", Steps(plan, plan.AfterPostProcess));
            Assert.AreEqual(0, plan.PostProcessSheet);
        }

        [Test]
        public void PostProcess_OnlyTheTopMostIsUsed()
        {
            var plan = Plan(Sheet(postProcess: true, until: 0), Sheet(postProcess: true, until: 2));
            Assert.AreEqual(1, plan.PostProcessSheet);
            Assert.AreEqual("Draw(0..6)", Steps(plan, plan.BeforePostProcess));
            Assert.AreEqual("Draw(7..7)", Steps(plan, plan.AfterPostProcess));
        }

        [Test]
        public void SkipBehind_StartsDrawingAtThatSheet()
        {
            var plan = Plan(Sheet(postProcess: true), Sheet(skip: true), Sheet());
            Assert.AreEqual(1, plan.StartSheet);
            // 描かないシートのポストプロセスは使わない
            Assert.AreEqual(ScreenSheetConstant.NoIndex, plan.PostProcessSheet);
            Assert.AreEqual("Draw(4..11)", Steps(plan, plan.AfterPostProcess));
        }

        [Test]
        public void Blur_BlursRightBeforeTheSheetsBack()
        {
            var plan = Plan(Sheet(), Sheet(blur: true));
            Assert.AreEqual(1, plan.BlurSheet);
            Assert.AreEqual("Draw(0..3) Blur(1) Draw(4..7)", Steps(plan, plan.AfterPostProcess));
        }

        [Test]
        public void Blur_OnlyTheTopMostIsUsed()
        {
            var plan = Plan(Sheet(), Sheet(blur: true), Sheet(blur: true));
            Assert.AreEqual(2, plan.BlurSheet);
            Assert.AreEqual("Draw(0..7) Blur(2) Draw(8..11)", Steps(plan, plan.AfterPostProcess));
        }

        [Test]
        public void Blur_AtOrBelowThePostProcessSheet_BlursBeforePostProcess()
        {
            var plan = Plan(Sheet(), Sheet(blur: true, postProcess: true, until: 2));
            Assert.AreEqual("Draw(0..3) Blur(1) Draw(4..6)", Steps(plan, plan.BeforePostProcess));
            Assert.AreEqual("Draw(7..7)", Steps(plan, plan.AfterPostProcess));
        }

        [Test]
        public void Blur_AboveThePostProcessSheet_BlursAfterPostProcess()
        {
            var plan = Plan(Sheet(postProcess: true, until: 1), Sheet(blur: true));
            Assert.AreEqual("Draw(0..1)", Steps(plan, plan.BeforePostProcess));
            Assert.AreEqual("Draw(2..3) Blur(1) Draw(4..7)", Steps(plan, plan.AfterPostProcess));
        }

        [Test]
        public void BlurOnASkipBehindSheet_HasNothingToBlur()
        {
            var plan = Plan(Sheet(), Sheet(skip: true, blur: true));
            Assert.AreEqual("Draw(4..7)", Steps(plan, plan.AfterPostProcess));
        }

        [Test]
        public void DrawRanges_CarryTheSortingLayerValues()
        {
            var plan = Plan(Sheet(), Sheet(blur: true));
            var draw = plan.AfterPostProcess.Ranges[1];
            Assert.AreEqual(4, draw.Lower);
            Assert.AreEqual(7, draw.Upper);
        }

        [Test]
        public void MissingLayers_AddNoDrawRanges()
        {
            var plan = new ScreenSheetDrawPlanModel();
            plan.Rebuild(new[] { Sheet(), Sheet(blur: true) }, Layout, new short[0], UntilLayerOf);
            Assert.AreEqual("", Steps(plan, plan.AfterPostProcess));
        }

        [Test]
        public void Warmup_Blurs_ThenDrawsEverything()
        {
            var plan = new ScreenSheetDrawPlanModel();
            plan.RebuildForWarmup(Layout, RuntimeValues);
            Assert.AreEqual(0, plan.BeforePostProcess.BlurInsertRangeIndex);
            Assert.AreEqual($"Draw(0..{Layout.LastPosition})", plan.BeforePostProcess.Ranges[0].ToString());
            Assert.IsTrue(plan.AfterPostProcess.IsEmpty);
        }

        [Test]
        public void SheetsBeyondTheLimit_AreNotDrawn()
        {
            var sheets = Enumerable.Range(0, Layout.MaxSheetCount + 2).Select(_ => Sheet()).ToArray();
            var plan = Plan(sheets);
            Assert.AreEqual($"Draw(0..{Layout.LastPosition})", Steps(plan, plan.AfterPostProcess));
        }

        // テストでは、上書きした層の ID をそのまま層の番号として扱う。上書きしていなければ最後の層まで
        private int UntilLayerOf(ScreenSheetOptions options) => options.OverridesPostProcessUntil ? options.PostProcessUntilLayer : -1;

        // ScreenSheetOptions は Inspector で設定するもので書き換え口が無いので、private フィールドへ入れる
        private IScreenSheetEntry Sheet(bool skip = false, bool blur = false, bool postProcess = false, int until = -1)
        {
            var options = new ScreenSheetOptions();
            SetField(options, "_skipBehind", skip);
            SetField(options, "_blurBehind", blur);
            SetField(options, "_postProcess", postProcess);
            SetField(options, "_overridePostProcessUntil", until >= 0);
            SetField(options, "_postProcessUntilLayer", until);
            return new FakeSheet(options);
        }

        private void SetField(object target, string name, object value)
        {
            var field = target.GetType().GetField(name, BindingFlags.Instance | BindingFlags.NonPublic);
            Assert.IsNotNull(field, name);
            field.SetValue(target, value);
        }

        private ScreenSheetDrawPlanModel Plan(params IScreenSheetEntry[] sheets)
        {
            var plan = new ScreenSheetDrawPlanModel();
            plan.Rebuild(sheets, Layout, RuntimeValues, UntilLayerOf);
            return plan;
        }

        // パスを RendererFeature と同じ読み方で「Draw(a..b) Blur(n) Draw(c..d)」の形に並べる。
        // n はぼかしが作用するシート（plan.BlurSheet）
        private string Steps(ScreenSheetDrawPlanModel plan, ScreenSheetDrawPass pass)
        {
            var steps = new List<string>();
            for (int i = 0; i < pass.Ranges.Count; i++)
            {
                if (i == pass.BlurInsertRangeIndex)
                {
                    steps.Add($"Blur({plan.BlurSheet})");
                }
                steps.Add(pass.Ranges[i].ToString());
            }
            return string.Join(" ", steps);
        }
    }

    /// <summary>
    /// SortingLayerNameHelper のテスト。
    /// </summary>
    public sealed class SortingLayerNameHelperTests
    {
        [Test]
        public void RuntimeName_IsPrefixedWithTheSheetIndex()
        {
            Assert.AreEqual("Runtime_BackEffect_7", SortingLayerNameHelper.RuntimeName("BackEffect", 7));
            Assert.IsTrue(SortingLayerNameHelper.IsRuntimeName("Runtime_BackEffect_7"));
            Assert.IsFalse(SortingLayerNameHelper.IsRuntimeName("BackEffect"));
        }
    }

    /// <summary>
    /// SheetLayout のテスト。
    /// </summary>
    public sealed class SheetLayoutTests
    {
        [Test]
        public void Positions_GoSheetBySheet_LayerByLayer()
        {
            var layout = new SheetLayout(4, 11);
            Assert.AreEqual(0, layout.Position(0, 0));
            Assert.AreEqual(6, layout.Position(1, 2));
            Assert.AreEqual(7, layout.LastPositionOf(1));
            Assert.AreEqual(43, layout.LastPosition);
            Assert.AreEqual(44, layout.RuntimeCount);
        }

        [Test]
        public void AnotherLayerCount_ChangesThePositions()
        {
            var layout = new SheetLayout(3, 2);
            Assert.AreEqual(4, layout.Position(1, 1));
            Assert.AreEqual(5, layout.LastPosition);
        }
    }
}
