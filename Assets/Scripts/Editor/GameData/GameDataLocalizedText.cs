using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEditor.Localization;
using UnityEngine.Localization.Tables;
using Object = UnityEngine.Object;

namespace ToriStudio.MemoryRogue.Editor.GameData
{
    /// <summary>
    /// 詳細パネル用に、表の項目を1つのロケールで読み書きする。Edit モードでは LocalizationSettings が使えないので、エディタの表を直に扱う。
    /// 読むとき、項目が無い・空なら Missing を立てる（パネルで目立たせる）。書くときは表と共有データ（キー）の両方を Undo に載せる。
    /// </summary>
    internal static class GameDataLocalizedText
    {
        // 書き込んだ後に呼ぶ（詳細パネルの表示を作り直す）
        public static event Action Changed;

        /// <summary>
        /// 表の項目1つを読んだ結果（文と、無い・空だったか）。
        /// </summary>
        public readonly struct Entry
        {
            public string Text { get; }

            public bool Missing { get; }

            public Entry(string text, bool missing)
            {
                Text = text;
                Missing = missing;
            }
        }

        public static List<string> LocaleCodes()
        {
            return LocalizationEditorSettings.GetLocales().Select(locale => locale.Identifier.Code).ToList();
        }

        public static Entry Read(string locale, string table, string key, object arguments = null)
        {
            var entry = FindTable(locale, table)?.GetEntry(key);
            if (entry == null || string.IsNullOrEmpty(entry.Value))
            {
                return new Entry("（訳がありません）", true);
            }
            return new Entry(Render(entry, arguments), false);
        }

        public static string ReadRaw(string locale, string table, string key)
        {
            return FindTable(locale, table)?.GetEntry(key)?.Value ?? string.Empty;
        }

        // smart が null なら、今の Smart の印をそのまま残す。キーが無ければ共有データに足す。値が同じなら何もしない
        public static bool Write(string locale, string table, string key, string value, bool? smart)
        {
            var collection = LocalizationEditorSettings.GetStringTableCollection(table);
            var stringTable = FindTable(locale, table);
            if (collection == null || stringTable == null || string.IsNullOrEmpty(key)) return false;

            var current = stringTable.GetEntry(key);
            bool sameSmart = current == null || smart == null || current.IsSmart == smart.Value;
            if (current != null && current.Value == value && sameSmart) return false;
            if (current == null && string.IsNullOrEmpty(value)) return false;

            Undo.RecordObjects(new Object[] { stringTable, collection.SharedData }, "テキストの編集");
            var entry = stringTable.AddEntry(key, value);
            if (smart.HasValue)
            {
                entry.IsSmart = smart.Value;
            }
            EditorUtility.SetDirty(stringTable);
            EditorUtility.SetDirty(collection.SharedData);
            Changed?.Invoke();
            return true;
        }

        private static StringTable FindTable(string locale, string table)
        {
            return LocalizationEditorSettings.GetStringTableCollection(table)?.StringTables
                .FirstOrDefault(candidate => candidate.LocaleIdentifier.Code == locale);
        }

        // 書式が壊れていても、パネルごと落とさずに理由を見せる
        private static string Render(StringTableEntry entry, object arguments)
        {
            try
            {
                return arguments == null ? entry.GetLocalizedString() : entry.GetLocalizedString(new[] { arguments });
            }
            catch (Exception exception)
            {
                return $"（書式エラー: {exception.Message}）";
            }
        }
    }
}
