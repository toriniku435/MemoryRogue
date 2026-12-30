using System.Linq;
using System.Reflection;
using NUnit.Framework;
using R3;
using UnityEngine;
using ToriStudio.MemoryRogue.Features.Battle;
using ToriStudio.MemoryRogue.Features.Cards;
using ToriStudio.MemoryRogue.Features.Statuses;
using ToriStudio.MemoryRogue.Features.Units;

namespace ToriStudio.MemoryRogue.Tests.EditMode
{
    /// <summary>
    /// 対策のカード：無効化（ウイルス・データ破損・即死）、バッファロック、エクスプロイトチェーン、
    /// グリッチ、メモリーリーク、デッキの投入上限
    /// </summary>
    public sealed class CounterplayCardTests
    {
        private static (BattleCardRig UseCase, CardPileModel Hand) NewDrawBattle(UnitStatusModel player)
        {
            var deck = new CardPileModel(Enumerable.Range(0, 10).Select(i => NewCard("C" + i)).ToArray());
            var hand = new CardPileModel(new CardData[0]);
            var useCase = new BattleCardRig(
                player,
                deck,
                hand,
                new CardPileModel(new CardData[0]),
                new ExecutionQueueModel(3),
                new CardSelectionModel(),
                _ => null);
            return (useCase, hand);
        }

        [Test]
        public void VirusImmunity_BlocksVirusAndWorm_ButNotOtherEffects()
        {
            var unit = new UnitStatusModel(100, 0);
            unit.StatusEffects.Add(new VirusImmunityStatusEffect());
            int blocked = 0;
            unit.StatusEffects.Blocked.Subscribe(_ => blocked++);

            unit.StatusEffects.Add(new PoisonStatusEffect(5));
            unit.StatusEffects.Add(new WormStatusEffect(2));
            unit.StatusEffects.Add(new BlockStatusEffect(5));

            Assert.AreEqual(2, blocked);
            Assert.IsFalse(unit.StatusEffects.Any(e => e.Id == PoisonStatusEffect.EffectId || e.Id == WormStatusEffect.EffectId));
            Assert.AreEqual(5, unit.StatusEffects.BlockValue);
        }

        [Test]
        public void CorruptionImmunity_BlocksHealReversal()
        {
            var unit = new UnitStatusModel(100, 0);
            unit.StatusEffects.Add(new CorruptionImmunityStatusEffect());

            unit.StatusEffects.Add(new HealReversalStatusEffect(2));

            Assert.IsFalse(unit.StatusEffects.Any(e => e.Id == HealReversalStatusEffect.EffectId));
        }

        [Test]
        public void KillImmunity_CancelsInstantKill_ButNotOrdinaryDamage()
        {
            var unit = new UnitStatusModel(100, 0);
            unit.StatusEffects.Add(new KillImmunityStatusEffect());

            unit.ChangeHp(HpChangeType.InstantKill, -100);
            Assert.AreEqual(100, unit.CurrentHp);

            unit.ChangeHp(HpChangeType.TakeAttackDamage, -30);
            Assert.AreEqual(70, unit.CurrentHp);
        }

        [Test]
        public void BufferLock_DrawsNothing_OnTheNextTurn_ThenWearsOff()
        {
            var player = new UnitStatusModel(100, 10);
            var (useCase, hand) = NewDrawBattle(player);

            // 自分のターン中に付く（その番は数えない）
            new BufferLockCardEffect(turns: 1).Execute(player, player);
            player.ResolveTurnEndEffects();

            player.ResolveTurnStartEffects();
            useCase.Draw.Draw();
            Assert.AreEqual(0, hand.Count, "次のターンはバッファが空");
            player.ResolveTurnEndEffects();

            player.ResolveTurnStartEffects();
            useCase.Draw.Draw();
            Assert.Greater(hand.Count, 0, "その次のターンは元に戻る");
        }

        [Test]
        public void BufferLock_UsedTwice_LocksTwoTurns()
        {
            var player = new UnitStatusModel(100, 10);
            var effect = new BufferLockCardEffect(turns: 1);
            effect.Execute(player, player);
            effect.Execute(player, player);
            player.ResolveTurnEndEffects();

            for (int turn = 0; turn < 2; turn++)
            {
                player.ResolveTurnStartEffects();
                Assert.AreEqual(
                    0,
                    player.StatusEffects.CalculateLimit(StatLimitType.DrawCap, int.MaxValue),
                    $"{turn + 1}ターン目もロック");
                player.ResolveTurnEndEffects();
            }

            player.ResolveTurnStartEffects();
            Assert.AreEqual(int.MaxValue, player.StatusEffects.CalculateLimit(StatLimitType.DrawCap, int.MaxValue));
        }

        [Test]
        public void ExploitChain_InOrder_KillsTheTarget()
        {
            var player = new UnitStatusModel(100, 10);
            var enemy = new UnitStatusModel(300, 0);

            Chain(1).Execute(player, player);
            Chain(2).Execute(player, player);
            Chain(3).Execute(player, enemy);

            Assert.AreEqual(0, enemy.CurrentHp);
            Assert.IsFalse(player.StatusEffects.Any(e => e.Id == ExploitChainStatusEffect.EffectId), "使い切ったチェーンは残らない");
        }

        [TestCase(2, 1, 3)]
        [TestCase(1, 3, 2)]
        [TestCase(3, 2, 1)]
        public void ExploitChain_OutOfOrder_DoesNothing(int first, int second, int third)
        {
            var player = new UnitStatusModel(100, 10);
            var enemy = new UnitStatusModel(300, 0);

            foreach (int step in new[] { first, second, third })
            {
                Chain(step).Execute(player, step == 3 ? enemy : player);
            }

            Assert.AreEqual(300, enemy.CurrentHp);
        }

        [Test]
        public void ExploitChain_BreaksAtTheEndOfTheTurn()
        {
            var player = new UnitStatusModel(100, 10);
            var enemy = new UnitStatusModel(300, 0);

            Chain(1).Execute(player, player);
            Chain(2).Execute(player, player);
            player.ResolveTurnEndEffects();
            player.ResolveTurnStartEffects();
            Chain(3).Execute(player, enemy);

            Assert.AreEqual(300, enemy.CurrentHp);
        }

        [Test]
        public void ExploitChain_OnlyTheLastStepTargetsTheOpponent()
        {
            Assert.IsFalse(Chain(1).TargetsOpponent);
            Assert.IsFalse(Chain(2).TargetsOpponent);
            Assert.IsTrue(Chain(3).TargetsOpponent);
        }

        [Test]
        public void ExploitChain_DoesNotKill_AKillImmuneTarget()
        {
            var player = new UnitStatusModel(100, 10);
            var enemy = new UnitStatusModel(300, 0);
            enemy.StatusEffects.Add(new KillImmunityStatusEffect());

            Chain(1).Execute(player, player);
            Chain(2).Execute(player, player);
            Chain(3).Execute(player, enemy);

            Assert.AreEqual(300, enemy.CurrentHp);
        }

        [Test]
        public void GlitchInject_GivesTheTargetAGlitchWithItsChanceAndInterruptCard()
        {
            var player = new UnitStatusModel(100, 10);
            var enemy = new UnitStatusModel(100, 0);
            var interrupt = ScriptableObject.CreateInstance<CardData>();

            new GlitchInjectCardEffect(turns: 2, percent: 50, interruptCard: interrupt).Execute(player, enemy);

            var glitch = enemy.StatusEffects.OfType<GlitchStatusEffect>().Single();
            Assert.AreEqual(50, glitch.Amount);
            Assert.AreSame(interrupt, glitch.InterruptCard);
            Assert.IsEmpty(player.StatusEffects.OfType<GlitchStatusEffect>());
            Object.DestroyImmediate(interrupt);
        }

        [Test]
        public void Glitch_KeepsTheFirstInterruptCard_WhenStacked()
        {
            var player = new UnitStatusModel(100, 10);
            var enemy = new UnitStatusModel(100, 0);
            var first = ScriptableObject.CreateInstance<CardData>();
            var second = ScriptableObject.CreateInstance<CardData>();

            new GlitchInjectCardEffect(turns: 2, percent: 50, interruptCard: first).Execute(player, enemy);
            new GlitchInjectCardEffect(turns: 3, percent: 50, interruptCard: second).Execute(player, enemy);

            var glitch = enemy.StatusEffects.OfType<GlitchStatusEffect>().Single();
            Assert.AreSame(first, glitch.InterruptCard);
            Assert.AreEqual(3, glitch.Value);
            Object.DestroyImmediate(first);
            Object.DestroyImmediate(second);
        }

        [Test]
        public void StaminaDrain_ReducesTheTargetsMemory()
        {
            var enemy = new UnitStatusModel(100, 0);
            var player = new UnitStatusModel(100, 10);

            new StaminaDrainCardEffect(amount: 3).Execute(enemy, player);

            Assert.AreEqual(7, player.Stamina.CurrentValue);
        }

        [Test]
        public void DeckEdit_RefusesASecondCopy_OfALimitedCard()
        {
            var limited = NewCard("Terminate", maxCopies: 1);
            var model = new DeckEditModel(new[] { limited, limited }, new CardData[0], 20);

            Assert.IsTrue(model.TryAddToDeck(limited));
            Assert.IsFalse(model.CanAddToDeck(limited));
            Assert.IsFalse(model.TryAddToDeck(limited));
        }

        [Test]
        public void AutoDeck_TakesAtMostTheLimit_OfALimitedCard()
        {
            var limited = NewCard("Terminate", maxCopies: 1);
            var owned = Enumerable.Repeat(limited, 5).ToArray();

            var deck = AutoDeckBuilder.Build(owned, new AutoDeckRule(0, 0, 5));

            Assert.AreEqual(1, deck.Count(c => c == limited));
        }

        private static CardData NewCard(string id, int maxCopies = 0, params CardEffectBase[] effects)
        {
            var card = ScriptableObject.CreateInstance<CardData>();
            typeof(CardData).GetField("_id", BindingFlags.Instance | BindingFlags.NonPublic).SetValue(card, id);
            typeof(CardData).GetField(
                "_effects",
                BindingFlags.Instance | BindingFlags.NonPublic).SetValue(card, effects);
            typeof(CardData).GetField(
                "_maxCopiesInDeck",
                BindingFlags.Instance | BindingFlags.NonPublic).SetValue(card, maxCopies);
            return card;
        }

        private ExploitChainCardEffect Chain(int step) => new ExploitChainCardEffect(step: step, finalStep: 3);
    }
}
