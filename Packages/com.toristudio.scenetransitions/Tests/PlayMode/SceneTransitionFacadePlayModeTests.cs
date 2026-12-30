#if UNITY_EDITOR
using System;
using System.Collections;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using System.Threading;
using Cysharp.Threading.Tasks;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace ToriStudio.SceneTransitions.Tests
{
    /// <summary>
    /// 遷移の順番（覆う→読み込む→入る→外す→見えたと伝える）と、途中で失敗しても覆ったまま止まらず、次の遷移ができること。
    /// シーンは本当に読み込む。Build Settings には足さず、行き先の名前をこのフォルダの空のシーンに読み替える。
    /// </summary>
    public sealed class SceneTransitionFacadePlayModeTests
    {
        private const string TestSceneName = "SceneTransitionTestScene";
        private const float TimeoutSeconds = 10f;

        private static readonly string[] FullSequence = { "Show", "BeginLoad", "Enter", "Hide", "Revealed" };

        private CallLog _log;
        private SceneManagerAPI _previousApi;
        private FakeHandle _handle;
        private FakeHook _hook;
        private SceneTransitionFacade _facade;

        [SetUp]
        public void SetUp()
        {
            _previousApi = SceneManagerAPI.overrideAPI;
            SceneManagerAPI.overrideAPI = new TestSceneApi();
            _log = new CallLog();
            _handle = new FakeHandle(_log);
            _hook = new FakeHook(_log);
            _facade = new SceneTransitionFacade();
            _facade.Initialize(_handle, _hook);
        }

        [TearDown]
        public void TearDown()
        {
            _facade.Dispose();
            SceneManagerAPI.overrideAPI = _previousApi;
        }

        [UnityTest]
        public IEnumerator LoadScene_CoversLoadsEntersThenReveals()
        {
            var data = new TestData(TestSceneName);
            _facade.LoadScene(data);
            yield return WaitForCall("Revealed");

            CollectionAssert.AreEqual(FullSequence, _log.Calls);
            Assert.AreSame(data, _hook.BeginLoadData);
            Assert.AreSame(data, _hook.EnteredData);
            Assert.AreEqual(TestSceneName, _hook.EnteredScene.name);
            Assert.AreEqual(_hook.EnteredScene, _hook.RevealedScene);
            Assert.AreEqual(SceneManager.GetActiveScene(), _hook.EnteredScene);
            Assert.IsTrue(_hook.IsLoadDisposed);
        }

        // 覆い終わる前に読み込むと、前の画面が消えるところが見えてしまう
        [UnityTest]
        public IEnumerator Load_WaitsUntilTheCoverIsUp()
        {
            _handle.ShowGate = new UniTaskCompletionSource();
            _facade.LoadScene(new TestData(TestSceneName));
            yield return WaitFrames();
            CollectionAssert.AreEqual(new[] { "Show" }, _log.Calls);

            _handle.ShowGate.TrySetResult();
            yield return WaitForCall("Revealed");
            CollectionAssert.AreEqual(FullSequence, _log.Calls);
        }

        [UnityTest]
        public IEnumerator Cover_StaysUntilTheSceneHasEntered()
        {
            _hook.EnterGate = new UniTaskCompletionSource();
            _facade.LoadScene(new TestData(TestSceneName));
            yield return WaitForCall("Enter");
            yield return WaitFrames();
            CollectionAssert.DoesNotContain(_log.Calls, "Hide");
            Assert.AreEqual(1f, _handle.Progress);

            _hook.EnterGate.TrySetResult();
            yield return WaitForCall("Revealed");
            CollectionAssert.AreEqual(FullSequence, _log.Calls);
        }

        [UnityTest]
        public IEnumerator EnterFails_LogsItAndStillLiftsTheCover()
        {
            LogAssert.Expect(LogType.Exception, new Regex("enter failed"));
            _hook.EnterGate = new UniTaskCompletionSource();
            _hook.EnterGate.TrySetException(new InvalidOperationException("enter failed"));

            _facade.LoadScene(new TestData(TestSceneName));
            yield return WaitForCall("Hide");
            yield return AssertCanLoadAgain();
        }

        [UnityTest]
        public IEnumerator EnterCanceled_StillLiftsTheCover()
        {
            _hook.EnterGate = new UniTaskCompletionSource();
            _hook.EnterGate.TrySetCanceled();

            _facade.LoadScene(new TestData(TestSceneName));
            yield return WaitForCall("Hide");
            yield return AssertCanLoadAgain();
        }

        [UnityTest]
        public IEnumerator RevealedFails_LogsItAndTheNextTransitionWorks()
        {
            ExpectFailure("Revealed");

            _facade.LoadScene(new TestData(TestSceneName));
            yield return WaitForCall("Revealed");
            yield return AssertCanLoadAgain();
        }

        // 見た目の失敗で、行き先へ進めなくなってはいけない
        [UnityTest]
        public IEnumerator ShowFails_LogsItAndStillLoadsAndLiftsTheCover()
        {
            ExpectFailure("Show");
            _facade.LoadScene(new TestData(TestSceneName));
            yield return WaitForCall("Revealed");
            CollectionAssert.AreEqual(FullSequence, _log.Calls);
            yield return AssertCanLoadAgain();
        }

        // 毎フレーム失敗しても、ログは1回だけ（2回目が出ると、待っていないログとしてこのテストが落ちる）
        [UnityTest]
        public IEnumerator ProgressFails_LogsItOnceAndStillLiftsTheCover()
        {
            ExpectFailure("SetProgress");
            _hook.EnterGate = new UniTaskCompletionSource();
            _facade.LoadScene(new TestData(TestSceneName));
            yield return WaitForCall("Enter");
            yield return WaitFrames();

            _hook.EnterGate.TrySetResult();
            yield return WaitForCall("Revealed");
            CollectionAssert.AreEqual(FullSequence, _log.Calls);
            yield return AssertCanLoadAgain();
        }

        // 見えたと伝わらないと、シーンが動き出さない
        [UnityTest]
        public IEnumerator HideFails_LogsItAndStillReveals()
        {
            ExpectFailure("Hide");
            _facade.LoadScene(new TestData(TestSceneName));
            yield return WaitForCall("Revealed");
            CollectionAssert.AreEqual(FullSequence, _log.Calls);
            yield return AssertCanLoadAgain();
        }

        [UnityTest]
        public IEnumerator BeginLoadFails_LiftsTheCoverWithoutLoading()
        {
            ExpectFailure("BeginLoad");
            _facade.LoadScene(new TestData(TestSceneName));
            yield return WaitForCall("Hide");
            yield return WaitFrames();

            CollectionAssert.AreEqual(new[] { "Show", "BeginLoad", "Hide" }, _log.Calls);
            yield return AssertCanLoadAgain();
        }

        // シーンはもう読み込まれているので、入り終わるのを待ってから見せる
        [UnityTest]
        public IEnumerator EndLoadFails_StillWaitsForTheSceneAndReveals()
        {
            ExpectFailure("EndLoad");
            _hook.EnterGate = new UniTaskCompletionSource();
            _facade.LoadScene(new TestData(TestSceneName));
            yield return WaitForCall("Enter");
            yield return WaitFrames();
            CollectionAssert.DoesNotContain(_log.Calls, "Hide");

            _hook.EnterGate.TrySetResult();
            yield return WaitForCall("Revealed");
            CollectionAssert.AreEqual(FullSequence, _log.Calls);
            yield return AssertCanLoadAgain();
        }

        // Build Settings に入れ忘れたシーン。元の画面に留まり、入っていないシーンを見えたとも伝えない
        [UnityTest]
        public IEnumerator MissingScene_LiftsTheCoverWithoutEntering()
        {
            LogAssert.Expect(LogType.Error, new Regex("NoSuchScene"));

            _facade.LoadScene(new TestData("NoSuchScene"));
            yield return WaitForCall("Hide");
            yield return WaitFrames();

            CollectionAssert.AreEqual(new[] { "Show", "BeginLoad", "Hide" }, _log.Calls);
            Assert.IsTrue(_hook.IsLoadDisposed);
            yield return AssertCanLoadAgain();
        }

        [UnityTest]
        public IEnumerator LoadScene_WhileTransitioning_IsRefused()
        {
            LogAssert.Expect(LogType.Error, new Regex("別のシーン遷移処理中"));
            _hook.EnterGate = new UniTaskCompletionSource();
            var first = new TestData(TestSceneName);
            _facade.LoadScene(first);
            yield return WaitForCall("Enter");

            _facade.LoadScene(new TestData(TestSceneName));
            _hook.EnterGate.TrySetResult();
            yield return WaitForCall("Revealed");
            yield return WaitFrames();

            CollectionAssert.AreEqual(FullSequence, _log.Calls);
            Assert.AreSame(first, _hook.EnteredData);
            yield return AssertCanLoadAgain();
        }

        [Test]
        public void LoadScene_WithoutData_DoesNotCover()
        {
            LogAssert.Expect(LogType.Error, new Regex("null"));
            _facade.LoadScene(null);
            Assert.IsEmpty(_log.Calls);
        }

        [UnityTest]
        public IEnumerator WithoutAHandle_EntersAndRevealsWithNoCover()
        {
            _facade.Initialize(null, _hook);
            _facade.LoadScene(new TestData(TestSceneName));
            yield return WaitForCall("Revealed");
            CollectionAssert.AreEqual(new[] { "BeginLoad", "Enter", "Revealed" }, _log.Calls);
        }

        private void ExpectFailure(string call)
        {
            LogAssert.Expect(LogType.Exception, new Regex(call + " failed"));
            _log.Failing = call;
        }

        // 失敗の後も「遷移中」のままにならず、次の遷移が最後まで進む
        private IEnumerator AssertCanLoadAgain()
        {
            yield return WaitFrames();
            _log.Clear();
            _hook.EnterGate = null;
            _facade.LoadScene(new TestData(TestSceneName));
            yield return WaitForCall("Revealed");
            CollectionAssert.AreEqual(FullSequence, _log.Calls);
        }

        private IEnumerator WaitForCall(string call)
        {
            float limit = Time.realtimeSinceStartup + TimeoutSeconds;
            while (!_log.Has(call))
            {
                Assert.Less(Time.realtimeSinceStartup, limit, $"{call} が来ない。来たもの: {string.Join(", ", _log.Calls)}");
                yield return null;
            }
        }

        // 来てはいけない呼び出しが来ないことを見るための間
        private IEnumerator WaitFrames()
        {
            for (int i = 0; i < 5; i++)
            {
                yield return null;
            }
        }

        /// <summary>
        /// 呼ばれた順の記録（テスト用）。Failing に名前を置くと、その呼び出しが例外を投げる。
        /// </summary>
        private sealed class CallLog
        {
            private readonly List<string> _calls = new List<string>();

            public IReadOnlyList<string> Calls => _calls;
            public string Failing { get; set; }

            public void Record(string call)
            {
                _calls.Add(call);
                ThrowIfFailing(call);
            }

            public bool Has(string call) => _calls.Contains(call);

            public void ThrowIfFailing(string call)
            {
                if (call == Failing) throw new InvalidOperationException(call + " failed");
            }

            public void Clear()
            {
                _calls.Clear();
                Failing = null;
            }
        }

        /// <summary>
        /// 行き先を自由に選べる遷移データ（テスト用）。
        /// </summary>
        private sealed class TestData : SceneTransitionData
        {
            public TestData(string destination) : base(destination) { }
        }

        /// <summary>
        /// テスト用のシーンの名前だけを、このパッケージの空のシーンに読み替える。ほかの名前は Unity の元の動きのまま。
        /// </summary>
        private sealed class TestSceneApi : SceneManagerAPI
        {
            private const string ScenePath =
                "Packages/com.toristudio.scenetransitions/Tests/PlayMode/Scenes/" + TestSceneName + ".unity";

            protected override AsyncOperation LoadSceneAsyncByNameOrIndex(
                string sceneName,
                int sceneBuildIndex,
                LoadSceneParameters parameters,
                bool mustCompleteNextFrame)
            {
                return sceneName == TestSceneName
                    ? EditorSceneManager.LoadSceneAsyncInPlayMode(ScenePath, parameters)
                    : base.LoadSceneAsyncByNameOrIndex(sceneName, sceneBuildIndex, parameters, mustCompleteNextFrame);
            }
        }

        /// <summary>
        /// 呼ばれた順を記録する覆い（テスト用）。ShowGate を置くと、覆い終わるのを待たせられる。
        /// </summary>
        private sealed class FakeHandle : ISceneTransitionHandle
        {
            private readonly CallLog _log;

            public UniTaskCompletionSource ShowGate { get; set; }
            public float Progress { get; private set; }

            public FakeHandle(CallLog log)
            {
                _log = log;
            }

            public UniTask ShowAsync(CancellationToken token)
            {
                _log.Record("Show");
                return ShowGate?.Task ?? UniTask.CompletedTask;
            }

            public void SetProgress(float progress)
            {
                Progress = progress;
                _log.ThrowIfFailing("SetProgress");
            }

            public UniTask HideAsync(CancellationToken token)
            {
                _log.Record("Hide");
                return UniTask.CompletedTask;
            }
        }

        /// <summary>
        /// 呼ばれた順と渡されたものを記録する入り方（テスト用）。EnterGate で、入り終わる時と失敗を決められる。
        /// </summary>
        private sealed class FakeHook : ISceneEnterHook
        {
            private readonly CallLog _log;

            public UniTaskCompletionSource EnterGate { get; set; }
            public SceneTransitionData BeginLoadData { get; private set; }
            public SceneTransitionData EnteredData { get; private set; }
            public Scene EnteredScene { get; private set; }
            public Scene RevealedScene { get; private set; }
            public bool IsLoadDisposed { get; private set; }

            public FakeHook(CallLog log)
            {
                _log = log;
            }

            public IDisposable BeginLoad(SceneTransitionData data)
            {
                BeginLoadData = data;
                IsLoadDisposed = false;
                _log.Record("BeginLoad");
                return new LoadScope(this);
            }

            public UniTask EnterAsync(Scene scene, SceneTransitionData data, CancellationToken token)
            {
                _log.Record("Enter");
                EnteredScene = scene;
                EnteredData = data;
                return EnterGate?.Task ?? UniTask.CompletedTask;
            }

            public void OnRevealed(Scene scene)
            {
                RevealedScene = scene;
                _log.Record("Revealed");
            }

            /// <summary>
            /// 読み込みの間だけ有効な登録の代わり（テスト用）。
            /// </summary>
            private sealed class LoadScope : IDisposable
            {
                private readonly FakeHook _hook;

                public LoadScope(FakeHook hook)
                {
                    _hook = hook;
                }

                public void Dispose()
                {
                    _hook.IsLoadDisposed = true;
                    _hook._log.ThrowIfFailing("EndLoad");
                }
            }
        }
    }
}
#endif
