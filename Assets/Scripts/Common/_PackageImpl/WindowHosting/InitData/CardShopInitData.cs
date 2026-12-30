using System;
using System.Collections.Generic;
using ToriStudio.WindowHosting;
using ToriStudio.MemoryRogue.Features.CardPacks;
using ToriStudio.MemoryRogue.Features.Cards;

namespace ToriStudio.MemoryRogue.Common.PackageImpl.WindowHosting
{
    /// <summary>
    /// ショップ。開くたびにその時点のトークンと持ち物を Func で読んで買い物を始め、買うたびにその場で伝える。
    /// 買い物の状態（モデル）はウインドウのもので、ランの状態は渡さない。
    /// </summary>
    public sealed class CardShopInitData : WindowInitData<EmptyShowData>, ICatalogWindowData
    {
        public WindowId Id => WindowId.CardShop;

        // 並べる順
        public IReadOnlyList<CardPackData> Packs { get; }

        public float PriceMultiplier { get; }

        public SinglePurchaseRule SingleRule { get; }

        public Func<int> GetTokens { get; }

        public Func<IReadOnlyList<CardData>> GetOwnedCards { get; }

        // 1個ごとに1件。上限はキャンペーンを通して数える
        public Func<IReadOnlyList<CardData>> GetPurchasedSingles { get; }

        // 手に入れたカード, そのうちシングルで買ったもの, 残りトークン
        public Action<CardData[], CardData[], int> OnPurchased { get; }

        public CardShopInitData(
            IReadOnlyList<CardPackData> packs,
            float priceMultiplier,
            SinglePurchaseRule singleRule,
            Func<int> getTokens,
            Func<IReadOnlyList<CardData>> getOwnedCards,
            Func<IReadOnlyList<CardData>> getPurchasedSingles,
            Action<CardData[], CardData[], int> onPurchased)
        {
            Packs = packs;
            PriceMultiplier = priceMultiplier;
            SingleRule = singleRule;
            GetTokens = getTokens;
            GetOwnedCards = getOwnedCards;
            GetPurchasedSingles = getPurchasedSingles;
            OnPurchased = onPurchased;
        }
    }
}
