using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using System.Threading;
using Cysharp.Threading.Tasks;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using Object = UnityEngine.Object;

namespace ToriStudio.WindowHosting.Tests
{
    /// <summary>
    /// 窓口の約束: Handler はすぐ返り、プレハブが届いたら生成・初期化して閉じた状態で揃う。揃う前は開けない。
    /// 失敗はログに出さず揃わないままにし、WaitReadyAsync を例外で終える。破棄したら読み込んだプレハブを返す
    /// </summary>
    public class WindowHostingFacadeTests
    {
        /// <summary>
        /// 開くときに何も要らないウインドウのデータ（テスト用）。
        /// </summary>
        private sealed class PlainData : WindowInitData<EmptyShowData>
        {
        }

        /// <summary>
        /// Initializer が受け取らない種類のデータ（テスト用）。
        /// </summary>
        private sealed class OtherData : WindowInitData<EmptyShowData>
        {
        }

        /// <summary>
        /// 開くときに ArgShowData を要るウインドウのデータ（テスト用）。
        /// </summary>
        private sealed class ArgData : WindowInitData<ArgShowData>
        {
        }

        /// <summary>
        /// 開くときに渡すもの（テスト用）。
        /// </summary>
        private sealed class ArgShowData : WindowShowData
        {
        }

        /// <summary>
        /// 呼ばれたことを記録する Presenter（テスト用）。
        /// </summary>
        private sealed class SpyPresenter : IWindowPresenter<EmptyShowData>
        {
            public bool IsOpen { get; private set; }
            public bool Initialized { get; private set; }
            public bool Disposed { get; private set; }
            public int HideImmediateCount { get; private set; }

            public void Initialize() => Initialized = true;
            public void Open(EmptyShowData _) => IsOpen = true;
            public void Close() => IsOpen = false;

            public void HideImmediate()
            {
                HideImmediateCount++;
                IsOpen = false;
            }

            public void Dispose() => Disposed = true;
        }

        /// <summary>
        /// SpyPresenter を作る Initializer（テスト用）。
        /// </summary>
        private sealed class SpyInitializer : WindowInitializerBase<PlainData, SpyPresenter>
        {
            public static SpyPresenter Last;

            protected override SpyPresenter Initialize(PlainData data)
            {
                Last = new SpyPresenter();
                return Last;
            }
        }

        /// <summary>
        /// 種類の合わない Presenter（EmptyShowData で開くのに、ArgShowData で開くデータで生成される）を作るための Initializer
        /// </summary>
        private sealed class ArgInitializer : WindowInitializerBase<ArgData, SpyPresenter>
        {
            protected override SpyPresenter Initialize(ArgData data) => new SpyPresenter();
        }

        /// <summary>
        /// プレハブを手で返すローダー（読み込みの終わり方を試す）。
        /// </summary>
        private sealed class FakeLoader : IWindowPrefabLoader
        {
            public GameObject Prefab;
            public UniTaskCompletionSource<GameObject> Pending;
            public Exception Failure;
            public readonly List<GameObject> Released = new List<GameObject>();

            // 届くタイミングをテストが決める（Pending）か、その場で返す。token は見ない（破棄の後に届く場合を作るため）
            public UniTask<GameObject> LoadAsync(WindowInitDataBase data, CancellationToken token)
            {
                if (Failure != null) return UniTask.FromException<GameObject>(Failure);
                if (Pending != null) return Pending.Task;
                return UniTask.FromResult(Prefab);
            }

            public void Release(WindowInitDataBase data, GameObject prefab) => Released.Add(prefab);
        }

        private readonly List<Object> _objects = new List<Object>();
        private FakeLoader _loader;
        private WindowHostingFacade _facade;
        private Transform _parent;

        [SetUp]
        public void SetUp()
        {
            _loader = new FakeLoader { Prefab = CreatePrefab<SpyInitializer>() };
            _parent = Track(new GameObject("Parent")).transform;
            SpyInitializer.Last = null;
            _facade = new WindowHostingFacade();
            _facade.Initialize(_loader);
        }

        [TearDown]
        public void TearDown()
        {
            _facade.Dispose();
            foreach (var obj in _objects)
            {
                if (obj != null)
                {
                    Object.DestroyImmediate(obj);
                }
            }
            _objects.Clear();
        }

        [Test]
        public void Create_WithLoadedPrefab_IsReadyInitializedAndClosed()
        {
            var handler = _facade.Create(new PlainData(), _parent);

            Assert.IsTrue(handler.IsReady);
            Assert.IsFalse(handler.IsOpen);
            Assert.IsTrue(SpyInitializer.Last.Initialized);
            Assert.AreEqual(1, SpyInitializer.Last.HideImmediateCount);
            Assert.AreEqual(1, _parent.childCount);
            handler.Dispose();
        }

        [Test]
        public void Show_AfterLoaded_OpensPresenter()
        {
            var handler = _facade.Create(new PlainData(), _parent);

            handler.Show();

            Assert.IsTrue(handler.IsOpen);
            handler.Dispose();
        }

        [Test]
        public void Show_BeforeLoaded_LogsErrorAndDoesNothing()
        {
            _loader.Pending = new UniTaskCompletionSource<GameObject>();
            var handler = _facade.Create(new PlainData(), _parent);
            LogAssert.Expect(LogType.Error, new Regex("まだ揃っていない"));

            handler.Show();

            Assert.IsFalse(handler.IsReady);
            Assert.IsFalse(handler.IsOpen);
            Assert.AreEqual(0, _parent.childCount);
            handler.Dispose();
        }

        [Test]
        public void WaitReadyAsync_CompletesWhenPendingLoadArrives()
        {
            _loader.Pending = new UniTaskCompletionSource<GameObject>();
            var handler = _facade.Create(new PlainData(), _parent);
            var waiting = handler.WaitReadyAsync(CancellationToken.None);
            Assert.AreEqual(UniTaskStatus.Pending, waiting.Status);

            _loader.Pending.TrySetResult(_loader.Prefab);

            Assert.AreEqual(UniTaskStatus.Succeeded, waiting.Status);
            Assert.IsTrue(handler.IsReady);
            handler.Dispose();
        }

        [Test]
        public void WaitReadyAsync_AfterLoaded_CompletesAtOnceAndCanBeAwaitedAgain()
        {
            var handler = _facade.Create(new PlainData(), _parent);

            Assert.AreEqual(UniTaskStatus.Succeeded, handler.WaitReadyAsync(CancellationToken.None).Status);
            Assert.AreEqual(UniTaskStatus.Succeeded, handler.WaitReadyAsync(CancellationToken.None).Status);
            handler.Dispose();
        }

        [Test]
        public void Dispose_BeforeLoaded_ReleasesArrivedPrefabWithoutCreating()
        {
            _loader.Pending = new UniTaskCompletionSource<GameObject>();
            var handler = _facade.Create(new PlainData(), _parent);
            var waiting = handler.WaitReadyAsync(CancellationToken.None);

            handler.Dispose();
            _loader.Pending.TrySetResult(_loader.Prefab);

            Assert.AreEqual(UniTaskStatus.Canceled, waiting.Status);
            Assert.AreEqual(0, _parent.childCount);
            Assert.IsNull(SpyInitializer.Last);
            CollectionAssert.AreEqual(new[] { _loader.Prefab }, _loader.Released);
        }

        [Test]
        public void Dispose_AfterLoaded_DisposesPresenterDestroysInstanceAndReleases()
        {
            var handler = _facade.Create(new PlainData(), _parent);
            var presenter = SpyInitializer.Last;

            handler.Dispose();

            Assert.IsTrue(presenter.Disposed);
            Assert.AreEqual(0, _parent.childCount);
            Assert.IsFalse(handler.IsReady);
            CollectionAssert.AreEqual(new[] { _loader.Prefab }, _loader.Released);
        }

        [Test]
        public void LoadFailure_FaultsWaitReadyAsync()
        {
            _loader.Pending = new UniTaskCompletionSource<GameObject>();
            var handler = _facade.Create(new PlainData(), _parent);
            var waiting = handler.WaitReadyAsync(CancellationToken.None);

            _loader.Pending.TrySetException(new InvalidOperationException("load failed"));

            AssertFaulted(waiting, "load failed");
            Assert.IsFalse(handler.IsReady);
            handler.Dispose();
        }

        [Test]
        public void NullPrefab_FaultsWaitReadyAsync()
        {
            _loader.Prefab = null;

            var handler = _facade.Create(new PlainData(), _parent);

            AssertFaulted(handler.WaitReadyAsync(CancellationToken.None), "読み込めませんでした");
            Assert.IsFalse(handler.IsReady);
            handler.Dispose();
        }

        [Test]
        public void PrefabWithoutInitializer_FaultsAndReleases()
        {
            _loader.Prefab = Track(new GameObject("NoInitializer"));

            var handler = _facade.Create(new PlainData(), _parent);

            AssertFaulted(handler.WaitReadyAsync(CancellationToken.None), "IWindowInitializer がありません");
            Assert.IsFalse(handler.IsReady);
            Assert.AreEqual(0, _parent.childCount);
            CollectionAssert.AreEqual(new[] { _loader.Prefab }, _loader.Released);
            handler.Dispose();
        }

        [Test]
        public void WrongInitData_FaultsAndInstanceDestroyed()
        {
            var handler = _facade.Create(new OtherData(), _parent);

            AssertFaulted(handler.WaitReadyAsync(CancellationToken.None), "PlainData で初期化します");
            Assert.IsFalse(handler.IsReady);
            Assert.AreEqual(0, _parent.childCount);
            handler.Dispose();
        }

        [Test]
        public void PresenterOfWrongKind_FaultsAndInstanceDestroyed()
        {
            _loader.Prefab = CreatePrefab<ArgInitializer>();

            var handler = _facade.Create(new ArgData(), _parent);

            AssertFaulted(handler.WaitReadyAsync(CancellationToken.None), "IWindowPresenter<ArgShowData> を実装していません");
            Assert.IsFalse(handler.IsReady);
            Assert.AreEqual(0, _parent.childCount);
            handler.Dispose();
        }

        private void AssertFaulted(UniTask task, string message)
        {
            Assert.AreEqual(UniTaskStatus.Faulted, task.Status);
            var exception = Assert.Catch(() => task.GetAwaiter().GetResult());
            StringAssert.Contains(message, exception.Message);
        }

        private GameObject CreatePrefab<TInitializer>() where TInitializer : Component
        {
            var prefab = Track(new GameObject(typeof(TInitializer).Name));
            prefab.AddComponent<TInitializer>();
            return prefab;
        }

        private T Track<T>(T obj) where T : Object
        {
            _objects.Add(obj);
            return obj;
        }
    }
}
