using System.Threading;
using Cysharp.Threading.Tasks;
using NUnit.Framework;

namespace ToriStudio.Framework2D.VContainer.Tests.EditMode
{
    /// <summary>
    /// Entry の基底は、シートが無ければシーン固有の順番（OnEnterAsync）を始めずに例外で終える（シーンへの入り方がそれを Fail として遷移へ渡す）
    /// </summary>
    public sealed class SceneEntryBaseTests
    {
        /// <summary>
        /// 呼ばれた順を記録する Entry（テスト用）。
        /// </summary>
        private sealed class SpyEntry : SceneEntryBase
        {
            public bool Entered;

            public SpyEntry(SceneEntryContext context) : base(context)
            {
            }

            protected override UniTask OnEnterAsync(CancellationToken token)
            {
                Entered = true;
                return UniTask.CompletedTask;
            }

            public override void OnRevealed()
            {
            }
        }

        [Test]
        public void EnterAsync_WithoutScreenSheet_FaultsWithoutEntering()
        {
            var entry = new SpyEntry(new SceneEntryContext(null, null));

            var entering = entry.EnterAsync(default);

            Assert.AreEqual(UniTaskStatus.Faulted, entering.Status);
            var exception = Assert.Catch(() => entering.GetAwaiter().GetResult());
            StringAssert.Contains("Screen Sheet", exception.Message);
            Assert.IsFalse(entry.Entered);
        }
    }
}
