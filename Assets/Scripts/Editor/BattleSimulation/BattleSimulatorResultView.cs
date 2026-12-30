using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UIElements;
using ToriStudio.MemoryRogue.Features.Cards;
using ToriStudio.MemoryRogue.Editor.GameData;

namespace ToriStudio.MemoryRogue.Editor.BattleSimulation
{
    /// <summary>
    /// シミュレーションの結果の表示。今回の数字と、1つ前の実行からの差を並べる。
    /// </summary>
    internal static class BattleSimulatorResultView
    {
        private static readonly Color WarningColor = new(1f, 0.75f, 0.3f);

        /// <summary>
        /// 実行1回分（どんな条件だったかと、その結果）。
        /// </summary>
        internal sealed class Run
        {
            public string Condition { get; }
            public BattleSimulationReport Report { get; }
            public IReadOnlyList<CardData> Deck { get; }
            public BattleCardStats CardStats { get; }

            public Run(
                string condition,
                BattleSimulationReport report,
                IReadOnlyList<CardData> deck,
                BattleCardStats cardStats)
            {
                Condition = condition;
                Report = report;
                Deck = deck;
                CardStats = cardStats;
            }
        }

        // previous は無ければ null
        public static VisualElement Create(Run latest, Run previous, string locale)
        {
            var root = new VisualElement();
            var box = GameDataPanelElements.Section("結果");
            root.Add(box);
            if (latest == null)
            {
                box.Add(GameDataPanelElements.Text("条件を入れて「実行」を押すと、ここに勝率などが出ます"));
                return root;
            }

            var report = latest.Report;
            var before = previous?.Report;
            box.Add(GameDataPanelElements.Text(latest.Condition));

            box.Add(SimulatorElements.BigNumber($"勝率 {report.WinRate:P1}"));
            box.Add(new ProgressBar { lowValue = 0f, highValue = 1f, value = report.WinRate });
            box.Add(GameDataPanelElements.Text($"本当の勝率は、およそ {report.WinRateLow:P1} 〜 {report.WinRateHigh:P1} の間"));

            box.Add(SimulatorElements.HeaderRow(before != null));
            box.Add(SimulatorElements.PercentRow("勝率", report.WinRate, before?.WinRate));
            box.Add(SimulatorElements.NumberRow("平均ターン数", report.AverageTurnCount, before?.AverageTurnCount));
            box.Add(SimulatorElements.NumberRow("勝ったときの残りHP", report.AverageRemainingHpOnVictory, before?.AverageRemainingHpOnVictory));
            box.Add(OutcomeRow("敗北（HPが0）", BattleSimulationOutcome.Defeat, report, before));
            box.Add(OutcomeRow("敗北（カード切れ）", BattleSimulationOutcome.DeckExhausted, report, before));
            box.Add(OutcomeRow("決着つかず", BattleSimulationOutcome.TimedOut, report, before));
            if (previous != null)
            {
                box.Add(GameDataPanelElements.Text($"前回: {previous.Condition}"));
            }

            var unusedNames = latest.Deck.Distinct()
                .Where(card => latest.CardStats.UseCountOf(card) == 0)
                .Select(card => CardListParts.NameOf(card, locale))
                .ToList();
            if (unusedNames.Count > 0)
            {
                // 使われないカードの数値を調整しても結果に出ないので、気づけるようにする
                var unused = GameDataPanelElements.Text(
                    $"一度も使われなかったコマンド: {string.Join("、", unusedNames)}（自動プレイが使い方を知らないか、使う場面が無かった。この結果では良し悪しを測れない）");
                unused.style.color = WarningColor;
                unused.style.marginTop = 8f;
                box.Add(unused);
            }

            var note = GameDataPanelElements.Text(
                "カードを選ぶのは、今のターンだけを見る単純な自動プレイ。人が遊ぶより勝率は低く出るので、調整の前後の比較に使う");
            note.style.opacity = 0.6f;
            note.style.marginTop = 8f;
            box.Add(note);
            root.Add(BattleSimulatorTurnChart.Create(report, before));
            root.Add(BattleSimulatorCardStatsView.Create(latest.Deck, latest.CardStats, previous?.CardStats, locale));
            return root;
        }

        private static VisualElement OutcomeRow(
            string label,
            BattleSimulationOutcome outcome,
            BattleSimulationReport report,
            BattleSimulationReport before)
        {
            return SimulatorElements.PercentRow(label, report.RateOf(outcome), before?.RateOf(outcome));
        }
    }
}
