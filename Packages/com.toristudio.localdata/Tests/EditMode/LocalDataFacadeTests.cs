using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace ToriStudio.LocalData.Tests
{
    /// <summary>
    /// LocalDataFacade と2つのリポジトリの型（単体・辞書）の決まり。保存先はメモリ上の偽物
    /// </summary>
    public sealed class LocalDataFacadeTests
    {
        private LocalDataFacade _localData;

        [SetUp]
        public void SetUp()
        {
            _localData = new LocalDataFacade();
        }

        /// <summary>
        /// 保存する値1つ（テスト用）。
        /// </summary>
        [Serializable]
        private sealed class Counter
        {
            public int value;
        }

        /// <summary>
        /// メモリに置くだけの保存先（テスト用）。
        /// </summary>
        private sealed class MemoryStore : ISaveStore
        {
            public readonly Dictionary<string, string> Files = new Dictionary<string, string>();

            public bool TryRead(string name, out string text) => Files.TryGetValue(name, out text);
            public void Write(string name, string text) => Files[name] = text;
            public void Delete(string name) => Files.Remove(name);
        }

        /// <summary>
        /// Counter を1件持つリポジトリ（テスト用）。
        /// </summary>
        private sealed class CounterRepository : SingleLocalDataRepository<Counter>
        {
            public CounterRepository(ISaveStore store, string key = "counter") : base(key, store)
            {
            }

            protected override Counter CreateDefault() => new Counter();
        }

        /// <summary>
        /// 型が違うだけの同じキーのリポジトリ（重複の検出を確かめる）。
        /// </summary>
        private sealed class OtherCounterRepository : SingleLocalDataRepository<Counter>
        {
            public OtherCounterRepository(ISaveStore store) : base("counter", store)
            {
            }

            protected override Counter CreateDefault() => new Counter();
        }

        /// <summary>
        /// 番号ごとに Counter を持つリポジトリ（テスト用）。
        /// </summary>
        private sealed class SlotRepository : DictionaryLocalDataRepository<int, Counter>
        {
            public SlotRepository(ISaveStore store) : base("slot", store, new[] { 0, 1 })
            {
            }
        }

        [Test]
        public void Initialize_LoadsEveryRepository()
        {
            var store = new MemoryStore();
            store.Files["counter"] = "{\"value\":3}";
            store.Files["slot_1"] = "{\"value\":7}";

            _localData.Initialize(new CounterRepository(store), new SlotRepository(store));

            Assert.AreEqual(3, _localData.Get<CounterRepository>().Data.value);
            var slots = _localData.Get<SlotRepository>();
            Assert.IsFalse(slots.TryGet(0, out _));
            Assert.IsTrue(slots.TryGet(1, out var slot));
            Assert.AreEqual(7, slot.value);
        }

        [Test]
        public void Get_Throws_ForAnUnregisteredType()
        {
            Assert.Throws<InvalidOperationException>(() => _localData.Get<CounterRepository>());
        }

        // 保存名が重なるものは、後のほうを登録しない
        [Test]
        public void Initialize_RefusesADuplicateKey()
        {
            var store = new MemoryStore();
            LogAssert.Expect(LogType.Error, new Regex("重なっている"));
            _localData.Initialize(new CounterRepository(store), new OtherCounterRepository(store));

            Assert.IsNotNull(_localData.Get<CounterRepository>());
            Assert.Throws<InvalidOperationException>(() => _localData.Get<OtherCounterRepository>());
        }

        [Test]
        public void Dispose_UnregistersEverything()
        {
            _localData.Initialize(new CounterRepository(new MemoryStore()));
            _localData.Dispose();

            Assert.Throws<InvalidOperationException>(() => _localData.Get<CounterRepository>());
        }

        [Test]
        public void Single_SaveAndDelete()
        {
            var store = new MemoryStore();
            var repository = new CounterRepository(store);
            repository.Data.value = 5;
            repository.Save();
            StringAssert.Contains("5", store.Files["counter"]);

            repository.Delete();
            Assert.IsFalse(store.Files.ContainsKey("counter"));
            Assert.AreEqual(0, repository.Data.value, "消したら初期値に戻る");
        }

        [Test]
        public void Dictionary_SavesOnlyThatKey_AndRefusesAnUnknownKey()
        {
            var store = new MemoryStore();
            var repository = new SlotRepository(store);
            repository.Set(0, new Counter { value = 1 });
            repository.Set(1, new Counter { value = 2 });
            repository.Save(1);

            Assert.IsFalse(store.Files.ContainsKey("slot_0"));
            Assert.IsTrue(store.Files.ContainsKey("slot_1"));
            Assert.Throws<ArgumentException>(() => repository.Set(2, new Counter()));

            repository.Delete(1);
            Assert.IsFalse(repository.TryGet(1, out _));
            Assert.IsFalse(store.Files.ContainsKey("slot_1"));
        }
    }
}
