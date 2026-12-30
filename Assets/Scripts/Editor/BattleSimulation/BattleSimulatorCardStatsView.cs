using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UIElements;
using ToriStudio.MemoryRogue.Features.Cards;
using ToriStudio.MemoryRogue.Editor.GameData;

namespace ToriStudio.MemoryRogue.Editor.BattleSimulation
{
    /// <summary>
    /// カードごとの成績の表。ダメージの多い順に並べ、棒の長さで見比べられるようにする。数えるのは BattleCardStats。
    /// </summary>
    internal static class BattleSimulatorCardStatsView
    {
        private const float NameWidth = 130f;
        private const float NumberWidth = 62f;
        private const float BarHeight = 10f;

        private static readonly Color BarColor = new Color32(0x33, 0x8c, 0xed, 0xff);

        // previous は無ければ null
        public static VisualElement Create(
            IReadOnlyList<CardData> deck,
            BattleCardStats stats,
            BattleCardStats previous,
            string locale)
        {
            var box = GameDataPanelElements.Section("コマンドごとの成績（1戦あたりの平均）");
            box.Add(Row("コマンド", null, "ダメージ", previous == null ? "" : "前回との差", "使用回数", "1回あたり"));

            var cards = deck.Distinct()
                .OrderByDescending(stats.DamageOf)
                .ThenByDescending(stats.UseCountOf)
                .ToList();
            float max = cards.Max(stats.DamagePerBattle);
            foreach (var card in cards)
            {
                float damage = stats.DamagePerBattle(card);
                var row = Row(
                    CardListParts.NameOf(card, locale),
                    Bar(max > 0f ? damage / max : 0f),
                    damage.ToString("0.0"),
                    previous == null ? "" : $"{damage - previous.DamagePerBattle(card):+0.0;-0.0;0.0}",
                    stats.UsesPerBattle(card).ToString("0.00"),
                    stats.UseCountOf(card) == 0 ? "-" : stats.DamagePerUse(card).ToString("0.0"));
                row.tooltip = Describe(card, deck, stats, locale);
                box.Add(row);
            }

            var note = GameDataPanelElements.Text(
                "ダメージは敵のHPが実際に減った量（ブロックされた分と、倒した後の余りは除く）。ウイルスなどは付けたコマンドの分に入る。"
                    + "強化やマルチスレッドで増えた分は、攻撃したコマンドの側に入る");
            note.style.opacity = 0.6f;
            note.style.marginTop = 8f;
            box.Add(note);
            return box;
        }

        private static string Describe(CardData card, IReadOnlyList<CardData> deck, BattleCardStats stats, string locale)
        {
            float share = stats.TotalDamage == 0 ? 0f : stats.DamageOf(card) / (float)stats.TotalDamage;
            return $"{CardListParts.NameOf(card, locale)}（デッキに{deck.Count(other => other == card)}枚）\n"
                + $"{stats.BattleCount}戦で {stats.UseCountOf(card):N0} 回使用、{stats.DamageOf(card):N0} ダメージ（全体の {share:P1}）";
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
            row.Add(label);

            var barArea = new VisualElement();
            barArea.style.flexGrow = 1f;
            barArea.style.flexBasis = 0f;
            if (bar != null)
            {
                barArea.Add(bar);
            }
            row.Add(barArea);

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
            bar.style.height = BarHeight;
            bar.style.width = Length.Percent(rate * 100f);
            bar.style.backgroundColor = BarColor;
            bar.style.borderTopRightRadius = 4f;
            bar.style.borderBottomRightRadius = 4f;
            return bar;
        }
    }
}
