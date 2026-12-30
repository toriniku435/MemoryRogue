using System.Threading;
using Cysharp.Threading.Tasks;
using NUnit.Framework;
using ToriStudio.MemoryRogue.Features.Battle;
using ToriStudio.MemoryRogue.BattleScene.Match;

namespace ToriStudio.MemoryRogue.Tests.EditMode
{
    /// <summary>
    /// 対戦（Match）のテスト: 決着までの進行を打ち切れること、あきらめた印、カード切れを1回だけ記録すること。
    /// </summary>
    public sealed class BattleMatchTests
    {
        private BattleRunUseCase _run;
        private UniTaskCompletionSource _turns;

        [SetUp]
        public void SetUp()
        {
            _run = new BattleRunUseCase();
            _turns = new UniTaskCompletionSource();
        }

        [Test]
        public void Run_IsDecided_OnlyAfterTheTurnsEnd()
        {
            var task = _run.RunAsync(_ => _turns.Task, CancellationToken.None).Preserve();
            Assert.IsFalse(_run.IsDecided);

            _turns.TrySetResult();

            Assert.AreEqual(UniTaskStatus.Succeeded, task.Status);
            Assert.IsFalse(task.GetAwaiter().GetResult());
            Assert.IsTrue(_run.IsDecided);
            Assert.IsFalse(_run.IsSurrendered);
        }

        // あきらめると途中で打ち切られ、打ち切られたことが返る（フェーズを決めるのは司令塔）
        [Test]
        public void Surrender_AbortsTheTurns_AndMarksIt()
        {
            var task = _run.RunAsync(WaitUntilCancelled, CancellationToken.None).Preserve();

            _run.Surrender();

            Assert.AreEqual(UniTaskStatus.Succeeded, task.Status);
            Assert.IsTrue(_run.IsDecided);
            Assert.IsTrue(_run.IsSurrendered);
            Assert.IsTrue(task.GetAwaiter().GetResult());
        }

        // 決着した後はあきらめられない（勝ちが負けにならない）
        [Test]
        public void Surrender_AfterTheBattleIsDecided_DoesNothing()
        {
            _run.RunAsync(_ => UniTask.CompletedTask, CancellationToken.None).Forget();

            _run.Surrender();

            Assert.IsFalse(_run.IsSurrendered);
        }

        // シーンを出るときの打ち切りは受け止めずに伝える
        [Test]
        public void OuterCancellation_IsNotSwallowed()
        {
            var outer = new CancellationTokenSource();
            var task = _run.RunAsync(WaitUntilCancelled, outer.Token).Preserve();

            outer.Cancel();

            Assert.AreEqual(UniTaskStatus.Canceled, task.Status);
            outer.Dispose();
        }

        private UniTask WaitUntilCancelled(CancellationToken ct)
        {
            ct.Register(() => _turns.TrySetCanceled(ct));
            return _turns.Task;
        }
    }
}
