using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UIElements;
using ToriStudio.MemoryRogue.Features.Run.Campaign;
using ToriStudio.MemoryRogue.Editor.BattleSimulation;
using ToriStudio.MemoryRogue.Editor.GameData;

namespace ToriStudio.MemoryRogue.Editor.RunSimulation
{
    /// <summary>
    /// ストーリーのシミュレーション結果の表示。踏破率、ステージごとの難しさ、ランクの内訳を、1つ前の実行と並べる。
    /// </summary>
    internal static class RunSimulatorResultView
    {
        private const float NameWidth = 250f;
        private const float NumberWidth = 74f;
        private const float BarHeight = 10f;

        /// <summary>
        /// 実行1回分（どんな条件だったかと、その結果）。
        /// </summary>
        internal sealed class Run
        {
            public string Condition { get; }
            public IReadOnlyList<string> StageNames { get; }
            public RunSimulationReport Report { get; }

            public Run(string condition, IReadOnlyList<string> stageNames, RunSimulationReport report)
            {
                Condition = condition;
                StageNames = stageNames;
                Report = report;
            }
        }

        // previous は無ければ null
        public static VisualElement Create(Run latest, Run previous)
        {
            var root = new VisualElement();
            if (latest == null)
            {
                var empty = GameDataPanelElements.Section("結果");
                empty.Add(GameDataPanelElements.Text("条件を入れて「実行」を押すと、ファーストビルドからボスまでを通した結果がここに出ます"));
                root.Add(empty);
                return root;
            }

            root.Add(CreateSummary(latest, previous));
            root.Add(CreateStages(latest, previous));
            root.Add(CreateRanks(latest.Report, previous?.Report));
            return root;
        }

        private static VisualElement CreateSummary(Run latest, Run previous)
        {
            var report = latest.Report;
            var before = previous?.Report;
            var box = GameDataPanelElements.Section("結果");
            box.Add(GameDataPanelElements.Text(latest.Condition));
            box.Add(SimulatorElements.BigNumber($"踏破率 {report.ClearRate.Rate:P1}"));
            box.Add(new ProgressBar { lowValue = 0f, highValue = 1f, value = report.ClearRate.Rate });
            box.Add(GameDataPanelElements.Text(
                $"本当の踏破率は、およそ {report.ClearRate.Low:P1} 〜 {report.ClearRate.High:P1} の間"));

            box.Add(SimulatorElements.HeaderRow(before != null));
            box.Add(SimulatorElements.PercentRow("踏破率", report.ClearRate.Rate, before?.ClearRate.Rate));
            box.Add(SimulatorElements.PercentRow("一度も負けずに踏破", report.FlawlessClearRate, before?.FlawlessClearRate));
            box.Add(SimulatorElements.NumberRow("負けた回数", report.AverageBackupBoostCount, before?.AverageBackupBoostCount));
            box.Add(SimulatorElements.NumberRow("残りトークン", report.AverageRemainingTokens, before?.AverageRemainingTokens));
            box.Add(SimulatorElements.NumberRow("最後の最大HP", report.AverageMaxHp, before?.AverageMaxHp));
            box.Add(SimulatorElements.NumberRow("最後の最大メモリー", report.AverageMaxMemory, before?.AverageMaxMemory));
            if (previous != null)
            {
                box.Add(GameDataPanelElements.Text($"前回: {previous.Condition}"));
            }
            box.Add(Note("残りトークンと最後の能力は、踏破したときの平均。カードを選ぶのは今のターンだけを見る単純な自動プレイなので、"
                + "人が遊ぶより負けやすい。調整の前後や、使い方どうしの比較に使う"));
            return box;
        }

        private static VisualElement CreateStages(Run latest, Run previous)
        {
            var box = GameDataPanelElements.Section("ステージごとの難しさ");
            box.Add(Row("ステージ", null, "初回の勝率", previous == null ? "" : "前回との差", "負けた回数", "着いた割合", "諦めた割合"));
            for (int i = 0; i < latest.Report.Stages.Count; i++)
            {
                var stage = latest.Report.Stages[i];
                bool hasReached = stage.ReachRate > 0f;
                float? before = FindPreviousWinRate(latest, previous, i);
                var row = Row(
                    latest.StageNames[i],
                    Bar(stage.FirstTryWinRate),
                    hasReached ? stage.FirstTryWinRate.ToString("P0") : "—",
                    hasReached ? SimulatorElements.PointDifference(stage.FirstTryWinRate, before) : "",
                    hasReached ? stage.AverageDefeatCount.ToString("0.0") : "—",
                    stage.ReachRate.ToString("P0"),
                    hasReached ? stage.GiveUpRate.ToString("P0") : "—");
                box.Add(row);
            }
            box.Add(Note("着いたランだけの数字。初回の勝率が急に落ちるステージが、難しさの山"));
            return box;
        }

        // 別のエピソードや、並べ替えた後のステージとは比べない
        private static float? FindPreviousWinRate(Run latest, Run previous, int index)
        {
            if (previous == null || index >= previous.StageNames.Count) return null;
            if (previous.StageNames[index] != latest.StageNames[index]) return null;

            var stage = previous.Report.Stages[index];
            return stage.ReachRate > 0f ? stage.FirstTryWinRate : (float?)null;
        }

        private static VisualElement CreateRanks(RunSimulationReport report, RunSimulationReport before)
        {
            var box = GameDataPanelElements.Section("ランク");
            box.Add(Row("", null, "割合", before == null ? "" : "前回との差"));
            foreach (var rank in Enum.GetValues(typeof(CampaignRank)).Cast<CampaignRank>().Reverse())
            {
                float rate = report.RankRate(rank);
                box.Add(Row(
                    rank.ToString(),
                    Bar(rate),
                    rate.ToString("P0"),
                    SimulatorElements.PointDifference(rate, before?.RankRate(rank))));
            }
            box.Add(Note("分母は実行した全部。踏破できなかったランはどのランクにも入らない"));
            return box;
        }

        private static VisualElement Row(string name, VisualElement bar, params string[] numbers)
        {
            var row = new VisualElement();
            row.style.flexDirection = FlexDirection.Row;
            row.style.alignItems = Align.Center;
            row.style.marginTop = 4f;
            var label = new Label(name);
            label.style.width = NameWidth;
            label.style.flexShrink = 0f;
            label.style.overflow = Overflow.Hidden;
            label.style.textOverflow = TextOverflow.Ellipsis;
            label.tooltip = name;
            row.Add(label);

            var track = new VisualElement();
            track.style.flexGrow = 1f;
            track.style.flexBasis = 0f;
            track.style.height = BarHeight;
            if (bar != null)
            {
                track.style.backgroundColor = new Color(0.5f, 0.5f, 0.5f, 0.15f);
                track.Add(bar);
            }
            row.Add(track);
            foreach (string number in numbers)
            {
                var cell = new Label(number);
                cell.style.width = NumberWidth;
                cell.style.flexShrink = 0f;
                cell.style.unityTextAlign = TextAnchor.MiddleRight;
                row.Add(cell);
            }
            return row;
        }

        private static VisualElement Bar(float rate)
        {
            var bar = new VisualElement();
            bar.style.width = Length.Percent(rate * 100f);
            bar.style.height = Length.Percent(100f);
            bar.style.backgroundColor = SimulatorElements.PrimaryColor;
            bar.style.borderTopRightRadius = 4f;
            bar.style.borderBottomRightRadius = 4f;
            return bar;
        }

        private static Label Note(string text)
        {
            var note = GameDataPanelElements.Text(text);
            note.style.opacity = 0.6f;
            note.style.marginTop = 8f;
            return note;
        }
    }
}
