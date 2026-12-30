using System.Collections.Generic;
using ToriStudio.WindowHosting;
using ToriStudio.MemoryRogue.Features.Cards;

namespace ToriStudio.MemoryRogue.Common.PackageImpl.WindowHosting
{
    /// <summary>
    /// ファーストビルドのウインドウを開くときに渡すもの。
    /// </summary>
    public sealed class FirstBuildShowData : WindowShowData
    {
        // 空なら何も見せない
        public IReadOnlyList<CardData> Cards { get; }

        // タイトルに出す
        public int PackCount { get; }

        // 閉じたときに伝える
        public int DeckCount { get; }

        public FirstBuildShowData(IReadOnlyList<CardData> cards, int packCount, int deckCount)
        {
            Cards = cards;
            PackCount = packCount;
            DeckCount = deckCount;
        }
    }
}
