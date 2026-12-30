using System;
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
    /// BattleCardQueueUseCase / BattleCardExecuteUseCase のテスト。
    /// </summary>
    public sealed class BattleCardUseCaseTests
    {
        // 操作の形を揃えるため、自分に効くカードも相手に作用するカードも等しく対象選択に入る。
        // どちらも対象を選ぶまでは積まれず、コストも払わない
        [TestCase(true)]
        [TestCase(false)]
        public void TrySelectCard_StartsTargetSelection_WithoutQueueing(bool targetsOpponent)
        {
            var effect = targetsOpponent
                ? (CardEffectBase)NewAttackEffect(6)
                : NewBlockEffect(5);
            var card = NewCard(cost: 1, effects: new[] { effect });
            var fixture = NewFixture(new[] { card });

            bool accepted = fixture.UseCase.Targeting.TrySelectCard(card);

            Assert.IsTrue(accepted);
            Assert.AreSame(card, fixture.UseCase.Choice.PendingCard.CurrentValue);
            Assert.AreEqual(0, fixture.Queue.Count);
            Assert.AreEqual(3, fixture.Player.Stamina.CurrentValue); // まだ払っていない
            Assert.AreEqual(1, fixture.Hand.Count);
        }

        /// <summary>
        /// 1回の戦闘分のモデル一式。テストごとに必要なものだけ触れるよう、まとめて組み立てて返す
        /// </summary>
        private sealed class Fixture
        {
            public UnitStatusModel Player;
            public UnitStatusModel Enemy;
            public CardPileModel Deck;
            public CardPileModel Hand;
            public CardPileModel Discard;
            public ExecutionQueueModel Queue;
            public CardSelectionModel Selection;
            public BattleCardRig UseCase;
        }

        // 自分に効くカードはプレイヤー自身を選んで積む
        [Test]
        public void SelectTarget_SelfCard_QueuesAgainstThePlayer()
        {
            var card = NewCard(cost: 1, effects: new CardEffectBase[] { NewBlockEffect(5) });
            var fixture = NewFixture(new[] { card });
            fixture.UseCase.Targeting.TrySelectCard(card);

            bool queued = fixture.UseCase.Targeting.SelectTarget(fixture.Player);

            Assert.IsTrue(queued);
            Assert.AreSame(fixture.Player, fixture.Queue.Cards[0].Target);
            Assert.AreEqual(2, fixture.Player.Stamina.CurrentValue);
            Assert.AreEqual(0, fixture.Hand.Count);
        }

        [Test]
        public void SelectTarget_QueuesPendingCard_WithChosenTarget()
        {
            var card = NewCard(cost: 1, effects: new CardEffectBase[] { NewAttackEffect(6) });
            var fixture = NewFixture(new[] { card });
            fixture.UseCase.Targeting.TrySelectCard(card);

            bool queued = fixture.UseCase.Targeting.SelectTarget(fixture.Enemy);

            Assert.IsTrue(queued);
            Assert.AreEqual(1, fixture.Queue.Count);
            Assert.AreSame(fixture.Enemy, fixture.Queue.Cards[0].Target);
            Assert.AreEqual(2, fixture.Player.Stamina.CurrentValue);
            Assert.AreEqual(0, fixture.Hand.Count);
            Assert.IsFalse(fixture.UseCase.Choice.IsChoosing);
            Assert.AreEqual(30, fixture.Enemy.CurrentHp); // 積んだだけではまだ効果は出ない
        }

        // 対象選択中でないユニットクリックは、ただの空振りにする
        [Test]
        public void SelectTarget_WithoutPendingCard_DoesNothing()
        {
            var fixture = NewFixture(new CardData[0]);

            Assert.IsFalse(fixture.UseCase.Targeting.SelectTarget(fixture.Enemy));
            Assert.AreEqual(0, fixture.Queue.Count);
        }

        // 「選択中のカードをもう一度押したら解除」はPresenter側（押されたViewで判断する）の仕事。
        // ここに置くと、同じCardDataの別の1枚を押したときまで解除になってしまう
        [Test]
        public void TrySelectCard_WhileSameCardIsPending_KeepsItPending()
        {
            var card = NewCard(cost: 1, effects: new CardEffectBase[] { NewAttackEffect(6) });
            var fixture = NewFixture(new[] { card, card }); // 同じカードが手札に2枚ある状態
            fixture.UseCase.Targeting.TrySelectCard(card);

            bool accepted = fixture.UseCase.Targeting.TrySelectCard(card);

            Assert.IsTrue(accepted);
            Assert.AreSame(card, fixture.UseCase.Choice.PendingCard.CurrentValue);
            Assert.AreEqual(0, fixture.Queue.Count);
            Assert.AreEqual(2, fixture.Hand.Count);
        }

        [Test]
        public void CancelSelection_DropsPendingCard_WithoutQueueingIt()
        {
            var card = NewCard(cost: 1, effects: new CardEffectBase[] { NewAttackEffect(6) });
            var fixture = NewFixture(new[] { card });
            fixture.UseCase.Targeting.TrySelectCard(card);

            fixture.UseCase.Targeting.CancelSelection();

            Assert.IsFalse(fixture.UseCase.Choice.IsChoosing);
            Assert.AreEqual(0, fixture.Queue.Count);
            Assert.AreEqual(1, fixture.Hand.Count);
            Assert.AreEqual(3, fixture.Player.Stamina.CurrentValue);
        }

        [Test]
        public void ExecuteNextQueuedCard_RunsHeadOfList_AndMovesCardToDiscard()
        {
            var card = NewCard(cost: 1, effects: new CardEffectBase[] { NewAttackEffect(6) });
            var fixture = NewFixture(new[] { card });
            fixture.UseCase.Targeting.TrySelectCard(card);
            fixture.UseCase.Targeting.SelectTarget(fixture.Enemy);

            bool executed = fixture.UseCase.Execute.ExecuteNext();

            Assert.IsTrue(executed);
            Assert.AreEqual(24, fixture.Enemy.CurrentHp);
            Assert.AreEqual(0, fixture.Queue.Count);
            Assert.AreEqual(1, fixture.Discard.Count);
            Assert.AreEqual(2, fixture.Player.Stamina.CurrentValue); // 実行では二重に払わない
        }

        // BattleFlowは「リストが尽きるまで」回すので、空振りが false で返ることに依存している
        [Test]
        public void ExecuteNextQueuedCard_EmptyList_ReturnsFalse()
        {
            var fixture = NewFixture(new CardData[0]);

            Assert.IsFalse(fixture.UseCase.Execute.ExecuteNext());
        }

        // 積んだあと実行までの間に対象が倒れた場合は、次の敵に振り直して撃つ
        [Test]
        public void ExecuteNextQueuedCard_TargetDefeated_RetargetsToTheAlternative()
        {
            var card = NewCard(cost: 1, effects: new CardEffectBase[] { NewAttackEffect(6) });
            var secondEnemy = new UnitStatusModel(maxHp: 30, maxStamina: 0);
            var fixture = NewFixture(new[] { card }, findAlternativeTarget: _ => secondEnemy);
            fixture.UseCase.Targeting.TrySelectCard(card);
            fixture.UseCase.Targeting.SelectTarget(fixture.Enemy);

            // 実行までの間に、狙っていた相手が倒れる
            fixture.Enemy.ChangeHp(HpChangeType.TakeAttackDamage, -fixture.Enemy.CurrentHp);
            fixture.UseCase.Execute.ExecuteNext();

            Assert.AreEqual(24, secondEnemy.CurrentHp); // 次の敵に入る
            Assert.AreEqual(0, fixture.Enemy.CurrentHp); // 死体には何も起きない
            Assert.AreEqual(1, fixture.Discard.Count); // カードは普通に消費される
        }

        // 振り直し先が無い（全滅済みなど）場合は元の対象のまま撃つ。BattleFlowがその前にループを抜ける
        [Test]
        public void ExecuteNextQueuedCard_TargetDefeated_WithoutAlternative_KeepsTheOriginalTarget()
        {
            var card = NewCard(cost: 1, effects: new CardEffectBase[] { NewAttackEffect(6) });
            var fixture = NewFixture(new[] { card });
            fixture.UseCase.Targeting.TrySelectCard(card);
            fixture.UseCase.Targeting.SelectTarget(fixture.Enemy);
            fixture.Enemy.ChangeHp(HpChangeType.TakeAttackDamage, -fixture.Enemy.CurrentHp);

            Assert.IsTrue(fixture.UseCase.Execute.ExecuteNext());
            Assert.AreEqual(0, fixture.Enemy.CurrentHp);
            Assert.AreEqual(1, fixture.Discard.Count);
        }

        // 対象が生きている限り、振り直し先は聞きに行かない
        [Test]
        public void ExecuteNextQueuedCard_LivingTarget_DoesNotAskForAnAlternative()
        {
            var card = NewCard(cost: 1, effects: new CardEffectBase[] { NewAttackEffect(6) });
            bool asked = false;
            var fixture = NewFixture(new[] { card }, findAlternativeTarget: _ => { asked = true; return null; });
            fixture.UseCase.Targeting.TrySelectCard(card);
            fixture.UseCase.Targeting.SelectTarget(fixture.Enemy);

            fixture.UseCase.Execute.ExecuteNext();

            Assert.IsFalse(asked);
            Assert.AreEqual(24, fixture.Enemy.CurrentHp);
        }

        [Test]
        public void ReturnQueuedCardToHand_PutsCardBack_AndRefundsStamina()
        {
            var card = NewCard(cost: 2, effects: new CardEffectBase[] { NewBlockEffect(5) });
            var fixture = NewFixture(new[] { card });
            fixture.UseCase.Targeting.TrySelectCard(card);
            fixture.UseCase.Targeting.SelectTarget(fixture.Player);

            fixture.UseCase.Queue.ReturnQueuedCardToHand(0);

            Assert.AreEqual(0, fixture.Queue.Count);
            Assert.AreEqual(1, fixture.Hand.Count);
            Assert.AreSame(card, fixture.Hand.Cards[0]);
            Assert.AreEqual(3, fixture.Player.Stamina.CurrentValue); // 払ったコストが戻る
            Assert.AreEqual(0, fixture.Discard.Count);
        }

        [Test]
        public void SwapQueuedCards_ChangesExecutionOrder()
        {
            var first = NewCard(cost: 0, effects: new CardEffectBase[] { NewAttackEffect(1) });
            var second = NewCard(cost: 0, effects: new CardEffectBase[] { NewAttackEffect(9) });
            var fixture = NewFixture(new[] { first, second });
            fixture.UseCase.Targeting.TrySelectCard(first);
            fixture.UseCase.Targeting.SelectTarget(fixture.Enemy);
            fixture.UseCase.Targeting.TrySelectCard(second);
            fixture.UseCase.Targeting.SelectTarget(fixture.Enemy);

            fixture.UseCase.Queue.SwapQueuedCards(0, 1);
            fixture.UseCase.Execute.ExecuteNext();

            Assert.AreEqual(21, fixture.Enemy.CurrentHp); // 入れ替えた結果、先に9ダメージの方が出る
        }

        [Test]
        public void RequestExecute_RaisesExecuteRequested_AndClearsSelection()
        {
            var card = NewCard(cost: 1, effects: new CardEffectBase[] { NewAttackEffect(6) });
            var fixture = NewFixture(new[] { card });
            fixture.UseCase.Targeting.TrySelectCard(card); // 対象選択中のまま実行ボタンを押した場合
            bool raised = false;
            fixture.UseCase.ExecutionQueue.ExecuteRequested.Subscribe(_ => raised = true);

            fixture.UseCase.Targeting.RequestExecute();

            Assert.IsTrue(raised);
            Assert.IsFalse(fixture.UseCase.Choice.IsChoosing);
        }

        [Test]
        public void DiscardHandAndQueue_DiscardsWholeHand()
        {
            var card = NewCard(cost: 0, effects: new CardEffectBase[0]);
            var fixture = NewFixture(new[] { card });

            fixture.UseCase.TurnEnd.DiscardHandAndQueue();

            Assert.AreEqual(0, fixture.Hand.Count);
            Assert.AreEqual(1, fixture.Discard.Count);
        }

        // 実行し切らずにターンが終わる経路は今は無いが、残っていても手札と同じく捨て札へ流す
        [Test]
        public void DiscardHandAndQueue_DiscardsLeftoverCards()
        {
            var card = NewCard(cost: 1, effects: new CardEffectBase[] { NewBlockEffect(5) });
            var fixture = NewFixture(new[] { card });
            fixture.UseCase.Targeting.TrySelectCard(card);
            fixture.UseCase.Targeting.SelectTarget(fixture.Player);

            fixture.UseCase.TurnEnd.DiscardHandAndQueue();

            Assert.AreEqual(0, fixture.Queue.Count);
            Assert.AreEqual(1, fixture.Discard.Count);
        }

        [Test]
        public void DrawPlayerCard_ReshufflesDiscardIntoDeck_WhenDeckRunsOut()
        {
            var deckCard = NewCard(cost: 0, effects: new CardEffectBase[0]);
            var discardCard = NewCard(cost: 0, effects: new CardEffectBase[0]);
            var fixture = NewFixture(new CardData[0]);
            fixture.Deck.AddCard(deckCard);
            fixture.Discard.AddCard(discardCard);

            fixture.UseCase.Draw.Draw();

            Assert.AreEqual(2, fixture.Hand.Count); // deckCardを引いたあと、捨て札を戻してdiscardCardも引く
            Assert.AreEqual(0, fixture.Deck.Count);
            Assert.AreEqual(0, fixture.Discard.Count);
        }

        [Test]
        public void GetRefusal_TellsWhyACardCannotBeQueued()
        {
            var cheap = NewCard(cost: 0, effects: new CardEffectBase[] { NewAttackEffect(1) });
            var expensive = NewCard(cost: 4, effects: new CardEffectBase[] { NewAttackEffect(1) });
            var fixture = NewFixture(new[] { cheap, cheap, expensive }, maxStamina: 3, maxQueueCount: 1);

            Assert.AreEqual(CardQueueRefusal.None, fixture.UseCase.Queue.GetRefusal(cheap));
            Assert.AreEqual(CardQueueRefusal.NotEnoughMemory, fixture.UseCase.Queue.GetRefusal(expensive));

            fixture.UseCase.Queue.Queue(cheap, -1, fixture.Enemy);
            Assert.AreEqual(CardQueueRefusal.QueueFull, fixture.UseCase.Queue.GetRefusal(cheap));
            Assert.AreEqual(2, fixture.Hand.Count, "聞くだけでは手札は動かない");
            Assert.AreEqual(3, fixture.Player.Stamina.CurrentValue);
        }

        // 積めるかを聞いても選択状態は変わらない（カーソルを合わせただけでは何も起きない）
        [Test]
        public void CanSelectCard_ReturnsTrue_WithoutChangingSelection_WhenAffordable()
        {
            var card = NewCard(cost: 1, effects: new CardEffectBase[] { NewAttackEffect(6) });
            var fixture = NewFixture(new[] { card });

            Assert.IsTrue(fixture.UseCase.Queue.CanSelectCard(card));
            Assert.IsNull(fixture.UseCase.Choice.PendingCard.CurrentValue);
        }

        [Test]
        public void CanSelectCard_ReturnsFalse_WhenNotEnoughStamina()
        {
            var card = NewCard(cost: 4, effects: new CardEffectBase[] { NewAttackEffect(6) });
            var fixture = NewFixture(new[] { card }, maxStamina: 3);

            Assert.IsFalse(fixture.UseCase.Queue.CanSelectCard(card));
        }

        // 選べない理由がメモリー不足かどうか（コストの数字の色を変えるのに使う）。実行リストが一杯かどうかは見ない
        [Test]
        public void CanAfford_OnlyLooksAtStamina()
        {
            var cheap = NewCard(cost: 0, effects: new CardEffectBase[] { NewAttackEffect(6) });
            var expensive = NewCard(cost: 4, effects: new CardEffectBase[] { NewAttackEffect(6) });
            var fixture = NewFixture(new[] { cheap, cheap, expensive }, maxStamina: 3, maxQueueCount: 1);
            fixture.UseCase.Targeting.TrySelectCard(cheap);
            fixture.UseCase.Targeting.SelectTarget(fixture.Enemy);

            Assert.IsTrue(fixture.UseCase.Queue.CanAfford(cheap)); // 実行リストは一杯だが、払えはする
            Assert.IsFalse(fixture.UseCase.Queue.CanSelectCard(cheap));
            Assert.IsFalse(fixture.UseCase.Queue.CanAfford(expensive));
        }

        [Test]
        public void CanSelectCard_ReturnsFalse_WhenCardListIsFull()
        {
            var card = NewCard(cost: 0, effects: new CardEffectBase[] { NewAttackEffect(6) });
            var fixture = NewFixture(new[] { card, card }, maxQueueCount: 1);
            fixture.UseCase.Targeting.TrySelectCard(card);
            fixture.UseCase.Targeting.SelectTarget(fixture.Enemy);

            Assert.IsFalse(fixture.UseCase.Queue.CanSelectCard(card));
        }

        // CardData's fields are all private [SerializeField]s (Inspector-only by design, see CardData.cs),
        // so tests build one via reflection rather than adding a test-only constructor to production code.
        private CardData NewCard(int cost, CardEffectBase[] effects)
        {
            var card = ScriptableObject.CreateInstance<CardData>();
            SetPrivateField(card, "_cost", cost);
            SetPrivateField(card, "_effects", effects);
            return card;
        }

        private void SetPrivateField(object target, string fieldName, object value)
        {
            var field = target.GetType().GetField(fieldName, BindingFlags.Instance | BindingFlags.NonPublic);
            field.SetValue(target, value);
        }

        private BasicAttackCardEffect NewAttackEffect(int damage)
        {
            var effect = new BasicAttackCardEffect(damage: damage);
            return effect;
        }

        private BasicBlockCardEffect NewBlockEffect(int blockAmount)
        {
            var effect = new BasicBlockCardEffect(blockAmount: blockAmount);
            return effect;
        }

        // findAlternativeTarget は「対象が倒れていたときの振り直し先」。既定では振り直さない
        private Fixture NewFixture(
            CardData[] handCards,
            int maxStamina = 3,
            int maxQueueCount = 3,
            Func<UnitStatusModel, UnitStatusModel> findAlternativeTarget = null)
        {
            var fixture = new Fixture
            {
                Player = new UnitStatusModel(maxHp: 30, maxStamina: maxStamina),
                Enemy = new UnitStatusModel(maxHp: 30, maxStamina: 0),
                Deck = new CardPileModel(new CardData[0]),
                Hand = new CardPileModel(handCards),
                Discard = new CardPileModel(new CardData[0]),
                Queue = new ExecutionQueueModel(maxQueueCount),
                Selection = new CardSelectionModel(),
            };

            fixture.UseCase = new BattleCardRig(
                fixture.Player,
                fixture.Deck,
                fixture.Hand,
                fixture.Discard,
                fixture.Queue,
                fixture.Selection,
                findAlternativeTarget ?? (_ => null));

            return fixture;
        }
    }
}
