using System.Reflection;
using System.Text.RegularExpressions;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using ToriStudio.MemoryRogue.Features.Cards;
using ToriStudio.MemoryRogue.Features.Units;
using ToriStudio.MemoryRogue.Foundation.MasterData;

namespace ToriStudio.MemoryRogue.Tests.EditMode
{
    /// <summary>
    /// 本物の一覧は使わず、テスト用のカードと敵を1つずつ載せた一覧で引く
    /// </summary>
    public sealed class MasterDataManagerTests
    {
        private MasterDataManager _manager;
        private CardData _card;
        private EnemyData _enemy;
        private CardCatalog _cardCatalog;
        private EnemyCatalog _enemyCatalog;

        [SetUp]
        public void SetUp()
        {
            _card = ScriptableObject.CreateInstance<CardData>();
            SetPrivateField(_card, typeof(CardData), "_id", "MasterDataManagerTests_Card");
            _enemy = ScriptableObject.CreateInstance<EnemyData>();
            SetPrivateField(_enemy, typeof(EnemyData), "_id", "MasterDataManagerTests_Enemy");

            _cardCatalog = ScriptableObject.CreateInstance<CardCatalog>();
            SetPrivateField(_cardCatalog, typeof(MasterDataCatalog<CardData>), "_items", new[] { _card });
            _enemyCatalog = ScriptableObject.CreateInstance<EnemyCatalog>();
            SetPrivateField(_enemyCatalog, typeof(MasterDataCatalog<EnemyData>), "_items", new[] { _enemy });

            _manager = new MasterDataManager();
            _manager.Initialize(new MasterDataCatalog[] { _cardCatalog, _enemyCatalog });
        }

        [TearDown]
        public void TearDown()
        {
            _manager.Dispose();
            Object.DestroyImmediate(_card);
            Object.DestroyImmediate(_enemy);
            Object.DestroyImmediate(_cardCatalog);
            Object.DestroyImmediate(_enemyCatalog);
        }

        [Test]
        public void Find_ReturnsTheDataOfThatTypeAndId()
        {
            Assert.AreSame(_card, _manager.Find<CardData>(_card.Id));
            Assert.AreSame(_enemy, _manager.Find<EnemyData>(_enemy.Id));
        }

        [Test]
        public void Find_ReturnsNullForAnEmptyIdWithoutAnError()
        {
            Assert.IsNull(_manager.Find<CardData>(null));
            Assert.IsNull(_manager.Find<CardData>(""));
        }

        // 無い ID はマネージャーがエラーを出す（呼ぶ側は null を飛ばすだけ）
        [Test]
        public void Find_LogsAnErrorForAMissingId()
        {
            LogAssert.Expect(LogType.Error, new Regex("MasterDataManagerTests_Missing"));
            Assert.IsNull(_manager.Find<EnemyData>("MasterDataManagerTests_Missing"));
        }

        // ID が別の型の一覧にあっても引けない
        [Test]
        public void Find_LooksOnlyInTheCatalogOfThatType()
        {
            LogAssert.Expect(LogType.Error, new Regex(_card.Id));
            Assert.IsNull(_manager.Find<EnemyData>(_card.Id));
        }

        // 古いセーブを読むときのように、無いことがありうる呼び手はエラーを出さずに確かめる
        [Test]
        public void TryFind_IsFalseForAMissingIdWithoutAnError()
        {
            Assert.IsFalse(_manager.TryFind<CardData>("MasterDataManagerTests_Missing", out var card));
            Assert.IsNull(card);
            Assert.IsTrue(_manager.TryFind<CardData>(_card.Id, out card));
            Assert.AreSame(_card, card);
        }

        [Test]
        public void Find_LogsAnErrorWhenThatTypeHasNoCatalog()
        {
            _manager.Initialize(new MasterDataCatalog[] { _cardCatalog });
            LogAssert.Expect(LogType.Error, new Regex("EnemyData"));
            Assert.IsNull(_manager.Find<EnemyData>(_enemy.Id));
        }

        [Test]
        public void Dispose_ForgetsTheCatalogs()
        {
            _manager.Dispose();
            LogAssert.Expect(LogType.Error, new Regex("CardData"));
            Assert.IsNull(_manager.Find<CardData>(_card.Id));
        }

        private void SetPrivateField(object target, System.Type declaringType, string name, object value)
        {
            declaringType.GetField(name, BindingFlags.NonPublic | BindingFlags.Instance).SetValue(target, value);
        }
    }
}
