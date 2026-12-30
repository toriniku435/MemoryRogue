using System;
using System.Collections.Generic;
using ToriStudio.WindowHosting;
using ToriStudio.MemoryRogue.Features.CardPacks;
using ToriStudio.MemoryRogue.Features.Cards;

namespace ToriStudio.MemoryRogue.Common.PackageImpl.WindowHosting
{
    /// <summary>
    /// カードのコレクション。並べるもの（何をどの順で）はタイトルが決めて、ただのリストで渡す。
    /// </summary>
    public sealed class CardCollectionInitData : WindowInitData<EmptyShowData>, ICatalogWindowData
    {
        public WindowId Id => WindowId.CardCollection;

        public IReadOnlyList<CardPackData> Packs { get; }

        // 並べる順
        public IReadOnlyList<CardData> AllCards { get; }

        // 開くたびに聞き直す
        public Func<ISet<string>> GetDiscoveredIds { get; }

        public CardCollectionInitData(
            IReadOnlyList<CardPackData> packs,
            IReadOnlyList<CardData> allCards,
            Func<ISet<string>> getDiscoveredIds)
        {
            Packs = packs;
            AllCards = allCards;
            GetDiscoveredIds = getDiscoveredIds;
        }
    }
}
