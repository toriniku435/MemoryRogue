using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using UnityEngine;
using UnityEngine.UIElements;

namespace ToriStudio.MemoryRogue.Editor.GameData
{
    /// <summary>
    /// アセットの id をキーにする表（名前・説明文など）を、選んでいるロケールで編集する枠。書き込むのは欄から離れたときで、Undo も効く。
    /// 他のロケールの文は参考に薄く並べる。数値を差し込む説明文は、差し込んだ結果と、CardDescriptionTemplateTests と同じ約束の破れを見せる。
    /// </summary>
    internal static class LocalizedTextEditor
    {
        private static readonly Regex Placeholder = new(@"\{(\w+)(?::[^{}]*)?\}");
        private static readonly Color WarningColor = new(1f, 0.75f, 0.3f);

        /// <summary>
        /// 編集する表1つ。Smart が null なら Smart の印は触らない。Values があれば、差し込む値として結果と約束の確認に使う。
        /// </summary>
        public sealed class Row
        {
            public string Label { get; }
            public string Table { get; }
            public bool Multiline { get; }
            public bool? Smart { get; }
            public Func<Dictionary<string, object>> Values { get; }

            public Row(
                string label,
                string table,
                bool multiline = false,
                bool? smart = null,
                Func<Dictionary<string, object>> values = null)
            {
                Label = label;
                Table = table;
                Multiline = multiline;
                Smart = smart;
                Values = values;
            }
        }

        public static VisualElement Create(string id, string locale, params Row[] rows)
        {
            var section = GameDataPanelElements.Section($"テキスト（ID: {id}・{locale}）");
            if (string.IsNullOrEmpty(id))
            {
                section.Add(GameDataPanelElements.Text("id が空なので、テキストを持てません。"));
                return section;
            }

            foreach (var row in rows)
            {
                section.Add(CreateRow(id, locale, row));
            }
            return section;
        }

        private static VisualElement CreateRow(string id, string locale, Row row)
        {
            var box = new VisualElement();
            box.style.marginBottom = 8f;

            var field = new TextField($"{row.Label}（{row.Table}）") { multiline = row.Multiline };
            field.textEdition.placeholder = "（訳がありません）";
            field.style.whiteSpace = WhiteSpace.Normal;
            box.Add(field);

            var preview = GameDataPanelElements.Text(string.Empty);
            preview.style.opacity = 0.85f;
            var warnings = GameDataPanelElements.Text(string.Empty);
            warnings.style.color = WarningColor;
            var others = GameDataPanelElements.Text(string.Empty);
            others.style.opacity = 0.5f;
            box.Add(preview);
            box.Add(warnings);
            box.Add(others);

            field.SetValueWithoutNotify(GameDataLocalizedText.ReadRaw(locale, row.Table, id));
            UpdateNotes(id, locale, row, field.value, preview, warnings, others);
            // 書き込むとウインドウが詳細パネルごと作り直す（ほかの表示の名前や説明も新しくなる）
            field.RegisterCallback<FocusOutEvent>(_ => GameDataLocalizedText.Write(
                locale,
                row.Table,
                id,
                field.value,
                row.Smart));
            return box;
        }

        private static void UpdateNotes(
            string id,
            string locale,
            Row row,
            string text,
            Label preview,
            Label warnings,
            Label others)
        {
            Dictionary<string, object> values = row.Values?.Invoke();
            bool hasPreview = values != null;
            var lines = new List<string>();
            if (hasPreview && !string.IsNullOrEmpty(text))
            {
                lines.Add("表示: " + GameDataLocalizedText.Read(locale, row.Table, id, values).Text);
            }
            if (hasPreview && values.Count > 0)
            {
                lines.Add("使える名前: " + string.Join(", ", values.Keys.Select(name => $"{{{name}}}")));
            }
            preview.text = string.Join("\n", lines);
            preview.style.display = hasPreview ? DisplayStyle.Flex : DisplayStyle.None;

            string warning = values == null || string.IsNullOrEmpty(text) ? string.Empty : CheckTemplate(text, values);
            warnings.text = warning;
            warnings.style.display = string.IsNullOrEmpty(warning) ? DisplayStyle.None : DisplayStyle.Flex;

            string other = string.Join(
                "\n",
                GameDataLocalizedText.LocaleCodes()
                .Where(code => code != locale)
                .Select(code => $"{code}: {GameDataLocalizedText.ReadRaw(code, row.Table, id)}"));
            others.text = other;
            others.style.display = string.IsNullOrEmpty(other) ? DisplayStyle.None : DisplayStyle.Flex;
        }

        // 数値は差し込みでだけ書く・差し込む名前はカードが持つ・カードが持つ値はすべて使う
        private static string CheckTemplate(string text, Dictionary<string, object> values)
        {
            var notes = new List<string>();
            var used = new HashSet<string>(Placeholder.Matches(text).Cast<Match>().Select(match => match.Groups[1].Value));
            if (Regex.IsMatch(Placeholder.Replace(text, string.Empty), "[0-9０-９]"))
            {
                notes.Add("数字は直接書かず、{名前} で差し込んでください。");
            }
            foreach (string name in used.Where(name => !values.ContainsKey(name)))
            {
                notes.Add($"{{{name}}} はこのコマンドにありません。");
            }
            foreach (string name in values.Keys.Where(name => !used.Contains(name)))
            {
                notes.Add($"{{{name}}} が使われていません。");
            }
            return string.Join("\n", notes);
        }
    }
}
