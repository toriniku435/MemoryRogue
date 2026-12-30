using System.Linq;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;
using ToriStudio.MemoryRogue.Features.CardPacks;
using ToriStudio.MemoryRogue.Features.Cards;
using ToriStudio.MemoryRogue.Window.CardShop.Models;

namespace ToriStudio.MemoryRogue.Tests.EditMode
{
    /// <summary>
    /// ショップの購入のきまり（パックとシングル購入）
    /// </summary>
    public sealed class CardShopModelTests
    {
        // ノーマル 40 / レア 90 / エピック 180、1種類 3 個まで
        private static readonly SinglePurchaseRule Rule = new SinglePurchaseRule(40, 90, 180, 3);

        private CardData _normal;
        private CardData _rare;
        private CardData _epic;
        private CardPackData _packA;
        private CardPackData _packB;

        [SetUp]
        public void SetUp()
        {
            _normal = Card("Normal", CardRarity.Normal);
            _rare = Card("Rare", CardRarity.Rare);
            _epic = Card("Epic", CardRarity.Epic);
            // 2つのパックに同じカードが入っていても、シングルの一覧には1回だけ並ぶ
            _packA = Pack(100, _epic, _normal);
            _packB = Pack(150, _rare, _normal, null);
        }

        // 所持数は、来る前から持っていた分と、この画面で買った分（パックから出た分も）の合計
        [Test]
        public void OwnedCount_IncludesWhatWasBoughtHere()
        {
            var model = new CardShopModel(new CardPurchaseModel(
                new[] { _packA, _packB },
                1000,
                new System.Random(0),
                1f,
                Rule,
                null,
                new[] { _normal, _normal, _rare }));
            Assert.AreEqual(2, model.Purchase.OwnedCountOf(_normal));
            Assert.AreEqual(0, model.Purchase.OwnedCountOf(_epic));

            model.SelectSingle(_epic);
            model.Buy();
            model.SelectPack(_packB);
            var drawn = model.Buy(); // 重みがノーマルだけなので、_packB からはノーマルだけが出る

            Assert.AreEqual(1, model.Purchase.OwnedCountOf(_epic));
            Assert.AreEqual(2 + drawn.Count(c => c == _normal), model.Purchase.OwnedCountOf(_normal));
        }

        [Test]
        public void Singles_AreDistinctAndOrderedByRarity()
        {
            var model = Create(1000);

            CollectionAssert.AreEqual(new[] { _normal, _rare, _epic }, model.Purchase.Singles.ToArray());
        }

        [Test]
        public void SinglePrice_FollowsRarityAndMultiplier()
        {
            var model = Create(1000, multiplier: 1.5f);

            Assert.AreEqual(60, model.Purchase.PriceOfSingle(_normal));
            Assert.AreEqual(135, model.Purchase.PriceOfSingle(_rare));
            Assert.AreEqual(270, model.Purchase.PriceOfSingle(_epic));
        }

        // 数は残り（上限 − これまでに買った数）まで。買うとその数だけ手に入り、トークンが減る
        [Test]
        public void BuyingSingles_StopsAtTheLimit()
        {
            var model = Create(1000, 1f, _rare);
            model.SelectSingle(_rare);

            Assert.AreEqual(2, model.Purchase.RemainingOf(_rare));
            model.IncreaseQuantity();
            Assert.IsFalse(model.CanIncreaseQuantity, "残り2つなので3つにはできない");

            var bought = model.Buy();

            CollectionAssert.AreEqual(new[] { _rare, _rare }, bought);
            Assert.AreEqual(1000 - 180, model.Purchase.Tokens);
            Assert.AreEqual(0, model.Purchase.RemainingOf(_rare));
            Assert.IsFalse(model.CanBuy, "売り切れは買えない");
            CollectionAssert.AreEqual(new[] { _rare, _rare }, model.Purchase.PurchasedSingles.ToArray());
            CollectionAssert.AreEqual(new[] { _rare, _rare }, model.Purchase.PurchasedCards.ToArray());
        }

        [Test]
        public void Singles_CannotBeBoughtWithoutEnoughTokens()
        {
            var model = Create(100);
            model.SelectSingle(_epic);

            Assert.IsFalse(model.CanBuy);
            Assert.AreEqual(0, model.Buy().Length);
            Assert.AreEqual(100, model.Purchase.Tokens);
        }

        // パックを買った分は、シングル購入の残りに数えない
        [Test]
        public void BuyingAPack_DoesNotUseUpSingles()
        {
            var model = Create(1000);
            model.SelectPack(_packA);

            var drawn = model.Buy();

            Assert.AreEqual(5, drawn.Length, "1チップ5コマンド");
            Assert.AreEqual(900, model.Purchase.Tokens);
            Assert.AreEqual(0, model.Purchase.PurchasedSingles.Count);
            Assert.AreEqual(3, model.Purchase.RemainingOf(_normal));
        }

        // タブを変えたら、選んでいたものは外れる（見えていないものを買わないように）
        [Test]
        public void SwitchingTab_ClearsTheSelection()
        {
            var model = Create(1000);
            model.SelectPack(_packA);

            model.SetTab(ShopTab.Singles);

            Assert.IsNull(model.SelectedPack);
            Assert.IsFalse(model.CanBuy);
        }

        [Test]
        public void SelectingASingle_ReplacesTheSelectedPack()
        {
            var model = Create(1000);
            model.SelectPack(_packA);

            model.SelectSingle(_normal);

            Assert.IsNull(model.SelectedPack);
            Assert.AreEqual(_normal, model.SelectedSingle);
            Assert.AreEqual(40, model.TotalPrice);
        }

        private void SetPrivateField(object target, string fieldName, object value)
        {
            var field = target.GetType().GetField(fieldName, BindingFlags.Instance | BindingFlags.NonPublic);
            field.SetValue(target, value);
        }

        private CardData Card(string id, CardRarity rarity)
        {
            var card = ScriptableObject.CreateInstance<CardData>();
            card.name = id;
            SetPrivateField(card, "_id", id);
            SetPrivateField(card, "_rarity", rarity);
            return card;
        }

        private CardPackData Pack(int price, params CardData[] cards)
        {
            var pack = ScriptableObject.CreateInstance<CardPackData>();
            SetPrivateField(pack, "_price", price);
            SetPrivateField(pack, "_cardCount", 5);
            SetPrivateField(pack, "_cards", cards);
            var weight = new RarityWeight();
            SetPrivateField(weight, "_rarity", CardRarity.Normal);
            SetPrivateField(weight, "_weight", 1);
            SetPrivateField(pack, "_rarityWeights", new[] { weight });
            return pack;
        }

        private CardShopModel Create(int tokens, float multiplier = 1f, params CardData[] prior)
        {
            return new CardShopModel(new CardPurchaseModel(
                new[] { _packA, _packB },
                tokens,
                new System.Random(0),
                multiplier,
                Rule,
                prior));
        }
    }
}
