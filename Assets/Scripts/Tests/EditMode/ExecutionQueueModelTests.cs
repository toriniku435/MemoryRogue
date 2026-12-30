using NUnit.Framework;
using R3;
using UnityEngine;
using ToriStudio.MemoryRogue.Features.Battle;
using ToriStudio.MemoryRogue.Features.Cards;
using ToriStudio.MemoryRogue.Features.Units;

namespace ToriStudio.MemoryRogue.Tests.EditMode
{
    /// <summary>
    /// ExecutionQueueModel のテスト。
    /// </summary>
    public sealed class ExecutionQueueModelTests
    {
        [Test]
        public void TryAdd_UpToMaxCount_Succeeds_ThenFails()
        {
            var model = new ExecutionQueueModel(maxCount: 2);

            Assert.IsTrue(model.TryAdd(NewQueuedCard()));
            Assert.IsTrue(model.TryAdd(NewQueuedCard()));
            Assert.IsTrue(model.IsFull);
            Assert.IsFalse(model.TryAdd(NewQueuedCard())); // 上限を超えて積めない
            Assert.AreEqual(2, model.Count);
        }

        [Test]
        public void RemoveAt_ReturnsCard_AndShrinksList()
        {
            var model = new ExecutionQueueModel(maxCount: 3);
            var first = NewQueuedCard();
            var second = NewQueuedCard();
            model.TryAdd(first);
            model.TryAdd(second);

            var removed = model.RemoveAt(0);

            Assert.AreSame(first, removed);
            Assert.AreEqual(1, model.Count);
            Assert.AreSame(second, model.Cards[0]);
        }

        // 空リストへの実行要求をモデル側で吸収しているので、呼び出し側は件数を見なくてよい
        [Test]
        public void RemoveAt_OutOfRange_ReturnsNull_AndDoesNotNotify()
        {
            var model = new ExecutionQueueModel(maxCount: 3);
            bool notified = false;
            model.Changed.Subscribe(_ => notified = true);

            Assert.IsNull(model.RemoveAt(0));
            Assert.IsNull(model.RemoveAt(-1));
            Assert.IsFalse(notified);
        }

        [Test]
        public void Swap_ExchangesTwoCards()
        {
            var model = new ExecutionQueueModel(maxCount: 3);
            var first = NewQueuedCard();
            var second = NewQueuedCard();
            model.TryAdd(first);
            model.TryAdd(second);

            model.Swap(0, 1);

            Assert.AreSame(second, model.Cards[0]);
            Assert.AreSame(first, model.Cards[1]);
        }

        // 端のカードは片側が範囲外になる。Viewはボタンを出さないが、モデル側でも何もしない
        [Test]
        public void Swap_OutOfRange_DoesNothing()
        {
            var model = new ExecutionQueueModel(maxCount: 3);
            var first = NewQueuedCard();
            model.TryAdd(first);
            bool notified = false;
            model.Changed.Subscribe(_ => notified = true);

            model.Swap(0, -1);
            model.Swap(0, 1);
            model.Swap(0, 0);

            Assert.AreSame(first, model.Cards[0]);
            Assert.IsFalse(notified);
        }

        [Test]
        public void Clear_EmptiesList_AndNotifiesOnlyWhenSomethingWasThere()
        {
            var model = new ExecutionQueueModel(maxCount: 3);
            int notifiedCount = 0;
            model.Changed.Subscribe(_ => notifiedCount++);

            model.Clear(); // 空のままなら通知しない
            Assert.AreEqual(0, notifiedCount);

            model.TryAdd(NewQueuedCard());
            model.Clear();

            Assert.AreEqual(0, model.Count);
            Assert.AreEqual(2, notifiedCount); // TryAddの分とClearの分
        }

        private QueuedCard NewQueuedCard()
        {
            return new QueuedCard(
                ScriptableObject.CreateInstance<CardData>(),
                new UnitStatusModel(maxHp: 30, maxStamina: 3));
        }
    }
}
