using System.Collections.Generic;
using UnityEngine.Localization.Settings;

namespace ToriStudio.MemoryRogue.Foundation.Localization
{
    /// <summary>
    /// 文字列テーブルを引く唯一の口と、UI ラベル（UIText）・選べる言語。ゲームの機能は知らない。
    /// カードや敵などデータに紐づく文は、テーブル名とキーを各機能の …TextHelper が決めて、ここを通して引く。
    /// </summary>
    public static class LocalizationHelper
    {
        public const string UiTextTable = "UIText";

        public static string GetLocalizedString(string tableName, string key)
        {
            return LocalizationSettings.StringDatabase.GetLocalizedString(tableName, key);
        }

        // {名前} の差し込み口に values の値を入れる
        public static string GetSmartString(string tableName, string key, IReadOnlyDictionary<string, object> values)
        {
            return LocalizationSettings.StringDatabase.GetLocalizedString(tableName, key, new object[] { values });
        }

        public static string GetUiText(UiTextKey key)
        {
            return GetLocalizedString(UiTextTable, key.ToString());
        }

        // 設定に並んだ順
        public static IReadOnlyList<LocaleOption> GetAvailableLocales()
        {
            var options = new List<LocaleOption>();
            foreach (var locale in LocalizationSettings.AvailableLocales.Locales)
            {
                if (locale == null) continue;
                var culture = locale.Identifier.CultureInfo;
                string name = culture != null ? culture.NativeName : locale.LocaleName;
                options.Add(new LocaleOption(locale.Identifier.Code, name));
            }
            return options;
        }

        // まだ決まっていなければ空
        public static string GetSelectedLocaleCode()
        {
            var locale = LocalizationSettings.SelectedLocale;
            return locale != null ? locale.Identifier.Code : "";
        }
    }
}
