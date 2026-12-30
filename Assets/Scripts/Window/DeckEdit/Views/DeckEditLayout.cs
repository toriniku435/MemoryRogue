namespace ToriStudio.MemoryRogue.Window.DeckEdit.Views
{
    /// <summary>
    /// デッキ編集ウインドウの表示のしかた。リストが見づらいときに、片方を隠してもう片方を広げる。
    /// 並びは切り替えボタンの並び（DeckEditWindowView._layoutButtons）と同じ。
    /// </summary>
    public enum DeckEditLayout
    {
        Both,
        DeckOnly,
        OwnedOnly,
    }
}
