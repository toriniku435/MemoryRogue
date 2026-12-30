using System.Linq;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;
using ToriStudio.MemoryRogue.Features.Cards;

namespace ToriStudio.MemoryRogue.Tests.EditMode
{
    /// <summary>
    /// AutoDeckBuilder のテスト。
    /// </summary>
    public sealed class AutoDeckBuilderTests
    {
        [Test]
        public void RoleOf_ClassifiesByEffectCategory()
        {
            Assert.AreEqual(CardRole.Attack, AutoDeckBuilder.RoleOf(Attack()));
            Assert.AreEqual(
                CardRole.Attack,
                AutoDeckBuilder.RoleOf(Card("Poison", CardRarity.Rare, 4, new BasicPoisonCardEffect(poisonAmount: 0))));
            Assert.AreEqual(CardRole.Defense, AutoDeckBuilder.RoleOf(Block()));
            Assert.AreEqual(CardRole.Support, AutoDeckBuilder.RoleOf(Heal()));
            Assert.AreEqual(
                CardRole.Support,
                AutoDeckBuilder.RoleOf(Card("Stun", CardRarity.Epic, 6, new StunCardEffect(turns: 1))));
        }

        // 攻撃と回復を併せ持つなら攻撃、ブロックと手札減少なら防御（主な役割で数える）
        [Test]
        public void RoleOf_MixedCardsCountAsTheirMainRole()
        {
            Assert.AreEqual(
                CardRole.Attack,
                AutoDeckBuilder.RoleOf(Card(
                    "Siphon",
                    CardRarity.Normal,
                    4,
                    new BasicAttackCardEffect(damage: 0),
                    new BasicHealCardEffect(healAmount: 0))));
            Assert.AreEqual(
                CardRole.Defense,
                AutoDeckBuilder.RoleOf(Card(
                    "Firewall",
                    CardRarity.Rare,
                    5,
                    new BasicBlockCardEffect(blockAmount: 0),
                    new HandSizeDownCardEffect(turns: 1, amount: 0))));
        }

        [Test]
        public void Build_FillsEachRoleUpToItsCount()
        {
            var owned = Enumerable.Range(0, 10).Select(_ => Attack())
                .Concat(Enumerable.Range(0, 10).Select(_ => Block()))
                .Concat(Enumerable.Range(0, 10).Select(_ => Heal()))
                .ToArray();

            var deck = AutoDeckBuilder.Build(owned, new AutoDeckRule(5, 3, 2));

            Assert.AreEqual(10, deck.Length);
            Assert.AreEqual(5, deck.Count(card => AutoDeckBuilder.RoleOf(card) == CardRole.Attack));
            Assert.AreEqual(3, deck.Count(card => AutoDeckBuilder.RoleOf(card) == CardRole.Defense));
            Assert.AreEqual(2, deck.Count(card => AutoDeckBuilder.RoleOf(card) == CardRole.Support));
        }

        // 役割の中では、レアリティが高いもの → コストが低いものを優先する
        [Test]
        public void Build_PrefersHigherRarityThenLowerCost()
        {
            var normalCheap = Attack(CardRarity.Normal, 2);
            var normalExpensive = Attack(CardRarity.Normal, 5);
            var rare = Attack(CardRarity.Rare, 6);

            var deck = AutoDeckBuilder.Build(new[] { normalExpensive, normalCheap, rare }, new AutoDeckRule(2, 0, 0));

            CollectionAssert.AreEquivalent(new[] { rare, normalCheap }, deck);
        }

        // 足りない役割の枠は、残りの良いもので埋める（デッキの枚数はそろえる）
        [Test]
        public void Build_FillsShortRolesWithTheBestOfTheRest()
        {
            var owned = Enumerable.Range(0, 8).Select(_ => Attack()).Concat(new[] { Block() }).ToArray();

            var deck = AutoDeckBuilder.Build(owned, new AutoDeckRule(4, 3, 2));

            Assert.AreEqual(9, deck.Length);
            Assert.AreEqual(1, deck.Count(card => AutoDeckBuilder.RoleOf(card) == CardRole.Defense));
        }

        // 同じカードの複数枚は別々に数える（1つの参照を何枚でも入れられる）
        [Test]
        public void Build_CountsCopiesOfTheSameAssetSeparately()
        {
            var attack = Attack();
            var deck = AutoDeckBuilder.Build(new[] { attack, attack, attack }, new AutoDeckRule(2, 0, 0));

            Assert.AreEqual(2, deck.Length);
            Assert.IsTrue(deck.All(card => card == attack));
        }

        [Test]
        public void Build_ReturnsWhatThereIsWhenOwnedIsShort()
        {
            var deck = AutoDeckBuilder.Build(new[] { Attack(), null, Block() }, new AutoDeckRule(10, 6, 4));

            Assert.AreEqual(2, deck.Length);
            CollectionAssert.AllItemsAreNotNull(deck);
        }

        // 癖: 優先するカードを持っている分だけ先に入れ、その役割の枠から引く
        [Test]
        public void Build_PutsCoreCardsFirst_WithinTheirRole()
        {
            var core = Attack(CardRarity.Normal, 6);
            var rare = Attack(CardRarity.Rare, 1);
            var owned = new[] { rare, rare, rare, core, Block(), Block() };

            var deck = AutoDeckBuilder.Build(owned, new AutoDeckRule(2, 1, 0, new[] { core, core }));

            Assert.AreEqual(3, deck.Length);
            Assert.AreEqual(1, deck.Count(card => card == core), "2枚望んでも、持っているのは1枚");
            Assert.AreEqual(1, deck.Count(card => card == rare));
            Assert.AreEqual(1, deck.Count(card => AutoDeckBuilder.RoleOf(card) == CardRole.Defense));
        }

        // 重ねる上限は守るが、ほかに入れるものが無ければ枚数を揃えるほうを取る
        [Test]
        public void Build_LimitsCopies_UnlessTheDeckWouldBeShort()
        {
            var rare = Attack(CardRarity.Rare);
            var normal = Attack();
            var rule = new AutoDeckRule(4, 0, 0, maxCopiesPerCard: 2);

            var varied = AutoDeckBuilder.Build(new[] { rare, rare, rare, normal, normal }, rule);
            var tooFew = AutoDeckBuilder.Build(new[] { rare, rare, rare, normal }, rule);

            Assert.AreEqual(2, varied.Count(card => card == rare));
            Assert.AreEqual(3, tooFew.Count(card => card == rare));
        }

        // 回復反転と一緒でなければ、敵を回復するだけのカードになる
        [Test]
        public void Build_LeavesOutOpponentHeal_WithoutHealReversal()
        {
            var opponentHeal = Card("RepairPacket", CardRarity.Rare, 1, new OpponentHealCardEffect(healAmount: 20));
            var reversal = Card("ReversePatch", CardRarity.Rare, 1, new HealReversalCardEffect(turns: 2));
            var rule = new AutoDeckRule(0, 0, 2);

            var alone = AutoDeckBuilder.Build(new[] { opponentHeal, Heal(CardRarity.Normal), Heal(CardRarity.Normal) }, rule);
            var together = AutoDeckBuilder.Build(new[] { opponentHeal, reversal, Heal(CardRarity.Normal) }, rule);
            var tooFew = AutoDeckBuilder.Build(new[] { opponentHeal, Heal(CardRarity.Normal) }, rule);

            CollectionAssert.DoesNotContain(alone, opponentHeal);
            CollectionAssert.AreEquivalent(new[] { opponentHeal, reversal }, together);
            CollectionAssert.Contains(tooFew, opponentHeal, "ほかに無ければ、枚数を揃えるほうを取る");
        }

        [Test]
        public void Build_TakesTheExploitChain_OnlyWhenComplete()
        {
            var chain = Enumerable.Range(1, 3)
                .Select(step => Card($"Step{step}", CardRarity.Epic, 1, new ExploitChainCardEffect(step, finalStep: 3)))
                .ToArray();
            var others = Enumerable.Range(0, 3).Select(_ => Heal(CardRarity.Normal)).ToArray();
            var rule = new AutoDeckRule(0, 0, 3);

            var partial = AutoDeckBuilder.Build(chain.Take(2).Concat(others).ToArray(), rule);
            var complete = AutoDeckBuilder.Build(chain.Concat(others).ToArray(), rule);

            CollectionAssert.AreEquivalent(others, partial);
            CollectionAssert.AreEquivalent(chain, complete);
        }

        // 欠けたチェーンを外して空いた枠に、回復反転の無いリペアパケットを入れない
        [Test]
        public void Build_ChecksAgain_AfterLeavingCardsOut()
        {
            var step = Card("Step1", CardRarity.Epic, 1, new ExploitChainCardEffect(step: 1, finalStep: 3));
            var opponentHeal = Card("RepairPacket", CardRarity.Rare, 1, new OpponentHealCardEffect(healAmount: 20));
            var heal = Heal(CardRarity.Normal);

            var deck = AutoDeckBuilder.Build(new[] { step, opponentHeal, heal }, new AutoDeckRule(0, 0, 1));

            CollectionAssert.AreEqual(new[] { heal }, deck);
        }

        [Test]
        public void Build_CheapFirst_PrefersLowerCost()
        {
            var cheap = Attack(CardRarity.Normal, 1);
            var rare = Attack(CardRarity.Rare, 5);

            var deck = AutoDeckBuilder.Build(
                new[] { rare, cheap },
                new AutoDeckRule(1, 0, 0, order: AutoDeckOrder.CheapFirst));

            CollectionAssert.AreEqual(new[] { cheap }, deck);
        }

        [Test]
        public void Build_IsDeterministic()
        {
            var owned = new[] { Heal(), Attack(CardRarity.Rare), Block(), Attack(), Block(CardRarity.Epic), Attack() };
            var rule = new AutoDeckRule(2, 1, 1);

            CollectionAssert.AreEqual(AutoDeckBuilder.Build(owned, rule), AutoDeckBuilder.Build(owned, rule));
        }

        private CardData Card(string id, CardRarity rarity, int cost, params CardEffectBase[] effects)
        {
            var card = ScriptableObject.CreateInstance<CardData>();
            card.name = id;
            SetPrivateField(card, "_id", id);
            SetPrivateField(card, "_rarity", rarity);
            SetPrivateField(card, "_cost", cost);
            SetPrivateField(card, "_effects", effects);
            return card;
        }

        private void SetPrivateField(object target, string fieldName, object value)
        {
            var field = target.GetType().GetField(fieldName, BindingFlags.Instance | BindingFlags.NonPublic);
            field.SetValue(target, value);
        }

        private CardData Attack(
            CardRarity rarity = CardRarity.Normal,
            int cost = 3) => Card("Attack", rarity, cost, new BasicAttackCardEffect(damage: 0));
        private CardData Block(
            CardRarity rarity = CardRarity.Normal,
            int cost = 3) => Card("Block", rarity, cost, new BasicBlockCardEffect(blockAmount: 0));
        private CardData Heal(
            CardRarity rarity = CardRarity.Rare,
            int cost = 3) => Card("Heal", rarity, cost, new BasicHealCardEffect(healAmount: 0));
    }
}
