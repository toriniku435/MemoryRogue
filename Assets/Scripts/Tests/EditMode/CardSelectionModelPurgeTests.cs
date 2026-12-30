using NUnit.Framework;
using R3;
using UnityEngine;
using ToriStudio.MemoryRogue.Features.Battle;
using ToriStudio.MemoryRogue.Features.Cards;
using ToriStudio.MemoryRogue.Features.Units;

namespace ToriStudio.MemoryRogue.Tests.EditMode
{
    /// <summary>
    /// パージする手札の選択で、選んだ数と「決定したい」がモデルを通ること
    /// （実行ボタンが決定ボタンになり、パネルの決定ボタンと同じ流れで積む）
    /// </summary>
    public sealed class CardSelectionModelPurgeTests
    {
        private CardData _card;

        [SetUp]
        public void SetUp()
        {
            _card = ScriptableObject.CreateInstance<CardData>();
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(_card);
        }

        // 1個も選んでいなければ決定できず、決定を求めても伝わらない
        [Test]
        public void CannotConfirm_UntilSomethingIsChosen()
        {
            var model = BeginChoice();
            int requested = 0;
            model.PurgeConfirmRequested.Subscribe(_ => requested++);

            Assert.IsFalse(model.CanConfirmPurge);
            Assert.IsFalse(model.RequestPurgeConfirm());
            Assert.AreEqual(0, requested);

            model.SetPurgeChosenCount(1);
            Assert.IsTrue(model.CanConfirmPurge);
            Assert.IsTrue(model.RequestPurgeConfirm());
            Assert.AreEqual(1, requested);
        }

        [Test]
        public void ChosenCount_RaisesOnlyOnChange_AndOnlyWhileChoosing()
        {
            var model = BeginChoice();
            int changed = 0;
            model.PurgeChosenCount.Skip(1).Subscribe(_ => changed++);

            model.SetPurgeChosenCount(1);
            model.SetPurgeChosenCount(1);
            Assert.AreEqual(1, changed);

            model.Clear();
            Assert.AreEqual(0, model.PurgeChosenCount.CurrentValue, "選択を終えたら 0 に戻る");
            model.SetPurgeChosenCount(2);
            Assert.AreEqual(0, model.PurgeChosenCount.CurrentValue, "選んでいないときは数を持たない");
            Assert.IsFalse(model.RequestPurgeConfirm());
        }

        // 選び直し（次のパージの選択）は 0 から
        [Test]
        public void NewChoice_StartsFromZero()
        {
            var model = BeginChoice();
            model.SetPurgeChosenCount(2);

            model.BeginPurgeChoice(_card, new UnitStatusModel(10, 0), capacity: 2);
            Assert.AreEqual(0, model.PurgeChosenCount.CurrentValue);
            Assert.IsFalse(model.CanConfirmPurge);
        }

        private CardSelectionModel BeginChoice()
        {
            var model = new CardSelectionModel();
            model.BeginPurgeChoice(_card, new UnitStatusModel(10, 0), capacity: 2);
            return model;
        }
    }
}
