using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using NUnit.Framework;
using VContainer;
using ToriStudio.SceneTransitions;

namespace ToriStudio.Framework2D.VContainer.Tests.EditMode
{
    /// <summary>
    /// SceneEnterSequence は Begin の後、どの道を通っても Complete / Fail / Cancel のどれかを1回だけ知らせる。
    /// 知らせが無いと遷移の覆いが外れないので、早く抜ける道と例外の道を確かめる
    /// </summary>
    public sealed class SceneEnterSequenceTests
    {
        /// <summary>
        /// シーンから届いた知らせを記録する受け手（テスト用）。
        /// </summary>
        private sealed class RecordingReceiver : ISceneEnterReceiver
        {
            public readonly List<string> Calls = new List<string>();

            public Exception Failure;

            public void Begin(Action onRevealed) => Calls.Add("Begin");

            public void Complete() => Calls.Add("Complete");

            public void Fail(Exception exception)
            {
                Calls.Add("Fail");
                Failure = exception;
            }

            public void Cancel() => Calls.Add("Cancel");
        }

        [Test]
        public void StartAsync_WithoutReceiver_ReportsNothing()
        {
            var builder = new ContainerBuilder();
            builder.RegisterInstance<SceneTransitionData>(new TestSceneData());
            using (var container = builder.Build())
            {
                var sequence = new SceneEnterSequence<TestSceneData>(container);

                Assert.AreEqual(UniTaskStatus.Succeeded, sequence.StartAsync(default).Status);
            }
        }

        [Test]
        public void StartAsync_DataOfAnotherScene_ReportsFail()
        {
            var receiver = new RecordingReceiver();
            using (var container = Build(receiver, new OtherSceneData()))
            {
                new SceneEnterSequence<TestSceneData>(container).StartAsync(default);

                CollectionAssert.AreEqual(new[] { "Begin", "Fail" }, receiver.Calls);
                StringAssert.Contains("受け取れない", receiver.Failure.Message);
            }
        }

        // Entry が登録されていないので引くところで投げる。投げ直さず Fail で遷移に渡す（ログは遷移の側で1回）
        [Test]
        public void StartAsync_ThrowingWhileEntering_ReportsFail()
        {
            var receiver = new RecordingReceiver();
            using (var container = Build(receiver, new TestSceneData()))
            {
                var starting = new SceneEnterSequence<TestSceneData>(container).StartAsync(default);

                CollectionAssert.AreEqual(new[] { "Begin", "Fail" }, receiver.Calls);
                Assert.IsNotNull(receiver.Failure);
                Assert.AreEqual(UniTaskStatus.Succeeded, starting.Status, "例外が VContainer の側にも出る");
            }
        }

        private IObjectResolver Build(ISceneEnterReceiver receiver, SceneTransitionData data)
        {
            var builder = new ContainerBuilder();
            builder.RegisterInstance(data);
            builder.RegisterInstance(receiver);
            return builder.Build();
        }
    }
}
