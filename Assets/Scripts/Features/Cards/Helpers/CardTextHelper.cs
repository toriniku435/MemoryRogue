using ToriStudio.MemoryRogue.Foundation.Localization;

namespace ToriStudio.MemoryRogue.Features.Cards
{
    /// <summary>
    /// カードの名前と説明の文。
    /// どのテーブルをどの ID で引くかはここだけが知り、呼ぶ側はデータを渡す。
    /// </summary>
    public static class CardTextHelper
    {
        public const string NameTable = "CardName";
        public const string DescriptionTable = "CardDescription";

        public static string GetName(CardData card)
        {
            return LocalizationHelper.GetLocalizedString(NameTable, card.Id);
        }

        // 文は Smart String で、カードの効果が持つ今の数値を差し込む
        public static string GetDescription(CardData card)
        {
            return LocalizationHelper.GetSmartString(DescriptionTable, card.Id, card.CreateDescriptionValues());
        }
    }
}
