namespace ToriStudio.MemoryRogue.Features.Cards
{
    /// <summary>
    /// 戦闘で使えるデッキの決まり（枚数と、カードごとに入れられる数）。
    /// 編集中や自動で組む途中に守らせるのは、DeckEditModel と AutoDeckBuilder。
    /// </summary>
    public static class DeckRule
    {
        // ちょうどこの枚数
        public const int MaxDeckSize = 20;

        // 所持数は見ない
        public static bool CanAddCopy(CardData card, int copiesInDeck)
        {
            return card.MaxCopiesInDeck <= 0 || copiesInDeck < card.MaxCopiesInDeck;
        }
    }
}
