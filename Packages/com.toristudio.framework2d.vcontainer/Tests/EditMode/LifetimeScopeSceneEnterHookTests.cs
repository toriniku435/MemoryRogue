using Cysharp.Threading.Tasks;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using VContainer;
using ToriStudio.SceneTransitions;

namespace ToriStudio.Framework2D.VContainer.Tests.EditMode
{
    /// <summary>
    /// LifetimeScopeSceneEnterHook がシーンのスコープに積むものと、入り終わるまでの待ち方。フックはシーンの型を知らないのでデータは SceneTransitionData として積み、
    /// 入るのはスコープ自身（SceneEnterSequence）。スコープが無いシーンで遷移が固まらないことも確かめる
    /// </summary>
    public sealed class LifetimeScopeSceneEnterHookTests
    {
        private static (
            LifetimeScopeSceneEnterHook Hook,
            SceneTransitionData Data,
            IObjectResolver Container) BuildScope()
        {
            var hook = new LifetimeScopeSceneEnterHook();
            var data = CreateData();
            hook.BeginLoad(data).Dispose();
            var builder = new ContainerBuilder();
            hook.ConfigureScope(builder, data);
            return (hook, data, builder.Build());
        }

        [Test]
        public void ConfigureScope_RegistersDataAsSceneTransitionDataAndTheHookAsReceiver()
        {
            var hook = new LifetimeScopeSceneEnterHook();
            var data = CreateData();
            var builder = new ContainerBuilder();
            hook.ConfigureScope(builder, data);

            using (var container = builder.Build())
            {
                Assert.AreSame(data, container.Resolve<SceneTransitionData>());
                Assert.AreSame(hook, container.Resolve<ISceneEnterReceiver>());
            }
        }

        [Test]
        public void EnterAsync_WithoutScope_EndsAtOnceWithAnError()
        {
            var hook = new LifetimeScopeSceneEnterHook();
            var data = CreateData();
            hook.BeginLoad(data).Dispose();

            LogAssert.Expect(LogType.Error, new System.Text.RegularExpressions.Regex("シーンのスコープ"));
            var entering = hook.EnterAsync(default(Scene), data, default);

            Assert.AreEqual(UniTaskStatus.Succeeded, entering.Status);
        }

        [Test]
        public void EnterAsync_WaitsUntilComplete_ThenOnRevealedReachesTheScene()
        {
            var (hook, data, container) = BuildScope();
            using (container)
            {
                var entering = hook.EnterAsync(default(Scene), data, default);
                var receiver = container.Resolve<ISceneEnterReceiver>();
                bool revealed = false;
                receiver.Begin(() => revealed = true);
                Assert.AreEqual(UniTaskStatus.Pending, entering.Status, "入り終わる前に終わった");

                receiver.Complete();
                Assert.AreEqual(UniTaskStatus.Succeeded, entering.Status);

                hook.OnRevealed(default(Scene));
                Assert.IsTrue(revealed);
            }
        }

        [Test]
        public void EnterAsync_CompletedBeforeIt_DoesNotWait()
        {
            var (hook, data, container) = BuildScope();
            using (container)
            {
                var receiver = container.Resolve<ISceneEnterReceiver>();
                receiver.Begin(() => { });
                receiver.Complete();

                Assert.AreEqual(UniTaskStatus.Succeeded, hook.EnterAsync(default(Scene), data, default).Status);
            }
        }

        // 失敗は遷移まで届けば、遷移がログに出して覆いを外す。届かなければ固まる
        [Test]
        public void EnterAsync_Failed_EndsFaulted()
        {
            var (hook, data, container) = BuildScope();
            using (container)
            {
                var entering = hook.EnterAsync(default(Scene), data, default);
                var receiver = container.Resolve<ISceneEnterReceiver>();
                receiver.Begin(() => { });
                receiver.Fail(new System.InvalidOperationException("test"));

                Assert.AreEqual(UniTaskStatus.Faulted, entering.Status);
                // 受け取らずに終えると、UniTask が後から（別のテストの最中に）未処理の例外としてログに出す
                Assert.Throws<System.InvalidOperationException>(() => entering.GetAwaiter().GetResult());
            }
        }

        [Test]
        public void EnterAsync_Canceled_EndsCanceled()
        {
            var (hook, data, container) = BuildScope();
            using (container)
            {
                var entering = hook.EnterAsync(default(Scene), data, default);
                var receiver = container.Resolve<ISceneEnterReceiver>();
                receiver.Begin(() => { });
                receiver.Cancel();

                Assert.AreEqual(UniTaskStatus.Canceled, entering.Status);
            }
        }

        private static SceneTransitionData CreateData()
        {
            return new OtherSceneData();
        }
    }
}
