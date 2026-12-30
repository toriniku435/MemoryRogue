using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;
using ToriStudio.MemoryRogue.Editor.GameData;

namespace ToriStudio.MemoryRogue.Editor.BattleSimulation
{
    /// <summary>
    /// 決着したターンの分布の棒グラフ。縦は全戦闘に占める割合で、勝ちの上に負けを積む。数えるのは BattleTurnDistribution。
    /// </summary>
    internal static class BattleSimulatorTurnChart
    {
        private const float PlotHeight = 130f;
        // 一番高い棒の上に数字を置く分
        private const float TopSpace = 18f;
        private const float AxisWidth = 36f;
        private const float MaxBarWidth = 24f;
        private const float SegmentGap = 2f;
        private const float LabelHeight = 16f;
        private const int MaxAxisLabels = 12;

        // 縦の目盛りの間隔（割合）
        private static readonly float[] TickSteps = { 0.01f, 0.02f, 0.05f, 0.1f, 0.2f, 0.25f };

        private static Color VictoryColor => SimulatorElements.PrimaryColor;

        private static Color LossColor => EditorGUIUtility.isProSkin
            ? new Color32(0xe7, 0x66, 0x24, 0xff)
            : new Color32(0xf4, 0x72, 0x30, 0xff);

        // previous は無ければ null
        public static VisualElement Create(BattleSimulationReport report, BattleSimulationReport previous)
        {
            var box = GameDataPanelElements.Section("決着したターン");
            var turns = report.Turns;
            if (turns.Bins.Count > 0)
            {
                box.Add(Legend("勝ち", VictoryColor, turns.VictoryMedian, previous?.Turns.VictoryMedian));
                box.Add(Legend("負け", LossColor, turns.LossMedian, previous?.Turns.LossMedian));
                box.Add(Chart(turns.Bins, report.Count));
            }
            if (turns.TimedOutCount > 0)
            {
                box.Add(GameDataPanelElements.Text($"決着がつかなかった {turns.TimedOutCount:N0} 戦は入れていない"));
            }
            return box;
        }

        private static VisualElement Legend(string name, Color color, int? median, int? previousMedian)
        {
            var row = new VisualElement();
            row.style.flexDirection = FlexDirection.Row;
            row.style.alignItems = Align.Center;

            var swatch = new VisualElement();
            swatch.style.width = 10f;
            swatch.style.height = 10f;
            swatch.style.marginRight = 6f;
            swatch.style.backgroundColor = color;
            row.Add(swatch);

            string center = median.HasValue ? $"真ん中は {median}ターン目" : "なし";
            string before = previousMedian.HasValue ? $"（前回 {previousMedian}ターン目）" : "";
            row.Add(new Label($"{name}  {center}{before}"));
            return row;
        }

        private static VisualElement Chart(IReadOnlyList<BattleTurnDistribution.Bin> bins, int battleCount)
        {
            int highest = bins.Max(bin => bin.Count);
            float highestShare = highest / (float)battleCount;
            float step = TickSteps.FirstOrDefault(candidate => highestShare <= candidate * 4f);
            int tickCount = Mathf.CeilToInt(highestShare / step - 0.0001f);
            float top = tickCount * step;

            var chart = new VisualElement();
            chart.style.height = TopSpace + PlotHeight + LabelHeight * 2f;
            chart.style.marginTop = 4f;

            var plot = new VisualElement();
            plot.style.position = Position.Absolute;
            plot.style.left = AxisWidth;
            plot.style.right = 0f;
            plot.style.top = TopSpace;
            plot.style.height = PlotHeight;
            chart.Add(plot);
            for (int i = 0; i <= tickCount; i++)
            {
                AddTick(plot, i / (float)tickCount, i * step);
            }

            var columns = new VisualElement();
            columns.style.flexDirection = FlexDirection.Row;
            columns.style.height = Length.Percent(100f);
            plot.Add(columns);
            int labelInterval = Mathf.CeilToInt(bins.Count / (float)MaxAxisLabels);
            bool isHighestLabeled = false;
            for (int i = 0; i < bins.Count; i++)
            {
                var column = Column(bins[i], battleCount, top);
                if (i % labelInterval == 0)
                {
                    column.Add(FloatingLabel(DescribeTurns(bins[i]), -LabelHeight));
                }
                if (!isHighestLabeled && bins[i].Count == highest)
                {
                    column.Add(FloatingLabel($"{highestShare:P0}", highestShare / top * PlotHeight + SegmentGap));
                    isHighestLabeled = true;
                }
                columns.Add(column);
            }

            var axisName = FloatingLabel("ターン", -LabelHeight * 2f);
            axisName.style.opacity = 0.7f;
            plot.Add(axisName);
            return chart;
        }

        private static void AddTick(VisualElement plot, float height, float share)
        {
            var line = new VisualElement { pickingMode = PickingMode.Ignore };
            line.style.position = Position.Absolute;
            line.style.left = 0f;
            line.style.right = 0f;
            line.style.bottom = height * PlotHeight;
            line.style.height = 1f;
            line.style.backgroundColor = new Color(0.5f, 0.5f, 0.5f, 0.3f);
            plot.Add(line);

            var label = new Label($"{share:P0}") { pickingMode = PickingMode.Ignore };
            label.style.position = Position.Absolute;
            label.style.left = -AxisWidth;
            label.style.width = AxisWidth - 6f;
            label.style.bottom = height * PlotHeight - LabelHeight / 2f;
            label.style.height = LabelHeight;
            label.style.unityTextAlign = TextAnchor.MiddleRight;
            label.style.opacity = 0.7f;
            plot.Add(label);
        }

        // 棒が低くてもマウスで指せるよう、縦いっぱいを1本分の受け口にする
        private static VisualElement Column(BattleTurnDistribution.Bin bin, int battleCount, float top)
        {
            var column = new VisualElement();
            column.style.flexGrow = 1f;
            column.style.flexBasis = 0f;
            column.style.paddingLeft = 1f;
            column.style.paddingRight = 1f;
            column.style.alignItems = Align.Center;
            column.style.justifyContent = Justify.FlexEnd;
            column.tooltip = $"{DescribeTurns(bin)}ターン目\n勝ち {bin.VictoryCount:N0} 戦（{bin.VictoryCount / (float)battleCount:P1}）\n"
                + $"負け {bin.LossCount:N0} 戦（{bin.LossCount / (float)battleCount:P1}）";
            column.RegisterCallback<PointerEnterEvent>(_ => column.style.backgroundColor = new Color(0.5f, 0.5f, 0.5f, 0.2f));
            column.RegisterCallback<PointerLeaveEvent>(_ => column.style.backgroundColor = StyleKeyword.Null);

            float unit = PlotHeight / (top * battleCount);
            if (bin.LossCount > 0)
            {
                float gap = bin.VictoryCount > 0 ? SegmentGap : 0f;
                var loss = Segment(bin.LossCount * unit - gap, LossColor, isTop: true);
                loss.style.marginBottom = gap;
                column.Add(loss);
            }
            if (bin.VictoryCount > 0)
            {
                column.Add(Segment(bin.VictoryCount * unit, VictoryColor, isTop: bin.LossCount == 0));
            }
            return column;
        }

        private static VisualElement Segment(float height, Color color, bool isTop)
        {
            var segment = new VisualElement { pickingMode = PickingMode.Ignore };
            segment.style.width = Length.Percent(100f);
            segment.style.maxWidth = MaxBarWidth;
            // 1戦だけの区間も見えるように
            segment.style.height = Mathf.Max(1f, height);
            segment.style.flexShrink = 0f;
            segment.style.backgroundColor = color;
            if (isTop)
            {
                segment.style.borderTopLeftRadius = 4f;
                segment.style.borderTopRightRadius = 4f;
            }
            return segment;
        }

        // 棒の幅より長い文字が、中央揃えのまま左右へはみ出せるようにする
        private static Label FloatingLabel(string text, float bottom)
        {
            var label = new Label(text) { pickingMode = PickingMode.Ignore };
            label.style.position = Position.Absolute;
            label.style.left = -20f;
            label.style.right = -20f;
            label.style.bottom = bottom;
            label.style.height = LabelHeight;
            label.style.unityTextAlign = TextAnchor.MiddleCenter;
            return label;
        }

        private static string DescribeTurns(BattleTurnDistribution.Bin bin)
        {
            return bin.FirstTurn == bin.LastTurn ? $"{bin.FirstTurn}" : $"{bin.FirstTurn}-{bin.LastTurn}";
        }
    }
}
