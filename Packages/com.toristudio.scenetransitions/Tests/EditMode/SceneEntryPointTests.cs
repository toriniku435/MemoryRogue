using System.Text.RegularExpressions;
using System.Threading;
using Cysharp.Threading.Tasks;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace ToriStudio.SceneTransitions.Tests
{
    /// <summary>
    /// 型付きの入口と既定の入り方の約束: 入口が受け取るのは自分の TData だけで、そのまま OnEnterAsync に渡す。
    /// 既定の入り方はシーンの入口を探して入り、受け取れないデータなら入らず、見えたら OnRevealed を伝える
    /// </summary>
    public class SceneEntryPointTests
    {
        /// <summary>
        /// 入口が受け取る遷移データ（テスト用）。
        /// </summary>
        private sealed class OwnData : SceneTransitionData
        {
            public OwnData() : base("Own") { }
        }

        /// <summary>
        /// 入口が受け取らない遷移データ（テスト用）。
        /// </summary>
        private sealed class OtherData : SceneTransitionData
        {
            public OtherData() : base("Other") { }
        }

        /// <summary>
        /// 呼ばれたことを記録する入口（テスト用）。
        /// </summary>
        private sealed class SpyEntryPoint : SceneEntryPoint<OwnData>
        {
            public bool Entered { get; private set; }
            public bool Revealed { get; private set; }
            public OwnData ReceivedData { get; private set; }

            protected override UniTask OnEnterAsync(OwnData data, CancellationToken token)
            {
                Entered = true;
                ReceivedData = data;
                return UniTask.CompletedTask;
            }

            protected override void OnRevealed()
            {
                Revealed = true;
            }
        }

        private GameObject _gameObject;
        private SpyEntryPoint _entry;
        private ISceneEntryPoint Entry => _entry;

        [SetUp]
        public void SetUp()
        {
            _gameObject = new GameObject("SceneEntryPointTests");
            _entry = _gameObject.AddComponent<SpyEntryPoint>();
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(_gameObject);
        }

        [Test]
        public void Accepts_OwnData()
        {
            Assert.IsTrue(Entry.Accepts(new OwnData()));
        }

        [Test]
        public void Accepts_RefusesNullAndOtherData()
        {
            Assert.IsFalse(Entry.Accepts(null));
            Assert.IsFalse(Entry.Accepts(new OtherData()));
        }

        [Test]
        public void EnterAsync_PassesDataToOnEnterAsync()
        {
            var data = new OwnData();

            Entry.EnterAsync(data, CancellationToken.None);

            Assert.IsTrue(_entry.Entered);
            Assert.AreSame(data, _entry.ReceivedData);
        }

        [Test]
        public void Hook_EntersTheScenesEntryPointAndForwardsRevealed()
        {
            var hook = new EntryPointSceneEnterHook();
            var scene = _gameObject.scene;
            var data = new OwnData();

            hook.EnterAsync(scene, data, CancellationToken.None);
            hook.OnRevealed(scene);

            Assert.AreSame(data, _entry.ReceivedData);
            Assert.IsTrue(_entry.Revealed);
        }

        [Test]
        public void Hook_WithDataTheEntryCannotTake_DoesNotEnter()
        {
            var hook = new EntryPointSceneEnterHook();
            var scene = _gameObject.scene;
            LogAssert.Expect(LogType.Error, new Regex("受け取れません"));

            hook.EnterAsync(scene, new OtherData(), CancellationToken.None);
            hook.OnRevealed(scene);

            Assert.IsFalse(_entry.Entered);
            Assert.IsFalse(_entry.Revealed);
        }

        [Test]
        public void Hook_RevealedForAnotherScene_IsNotForwarded()
        {
            var hook = new EntryPointSceneEnterHook();

            hook.EnterAsync(_gameObject.scene, new OwnData(), CancellationToken.None);
            hook.OnRevealed(default(Scene));

            Assert.IsFalse(_entry.Revealed);
        }
    }
}
