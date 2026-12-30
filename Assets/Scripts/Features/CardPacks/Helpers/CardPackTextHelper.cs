using ToriStudio.MemoryRogue.Foundation.Localization;

namespace ToriStudio.MemoryRogue.Features.CardPacks
{
    /// <summary>
    /// パックの名前と説明の文。
    /// どのテーブルをどの ID で引くかはここだけが知り、呼ぶ側はデータを渡す。
    /// </summary>
    public static class CardPackTextHelper
    {
        public const string NameTable = "CardPackName";
        public const string DescriptionTable = "CardPackDescription";

        public static string GetName(CardPackData pack)
        {
            return LocalizationHelper.GetLocalizedString(NameTable, pack.Id);
        }

        public static string GetDescription(CardPackData pack)
        {
            return LocalizationHelper.GetLocalizedString(DescriptionTable, pack.Id);
        }
    }
}
