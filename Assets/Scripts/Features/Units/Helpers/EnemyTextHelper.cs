using ToriStudio.MemoryRogue.Foundation.Localization;

namespace ToriStudio.MemoryRogue.Features.Units
{
    /// <summary>
    /// 敵の名前と特徴の文。
    /// どのテーブルをどの ID で引くかはここだけが知り、呼ぶ側はデータを渡す。
    /// </summary>
    public static class EnemyTextHelper
    {
        public const string NameTable = "EnemyName";
        public const string DescriptionTable = "EnemyDescription";

        public static string GetName(EnemyData enemy)
        {
            return LocalizationHelper.GetLocalizedString(NameTable, enemy.Id);
        }

        public static string GetDescription(EnemyData enemy)
        {
            return LocalizationHelper.GetLocalizedString(DescriptionTable, enemy.Id);
        }
    }
}
