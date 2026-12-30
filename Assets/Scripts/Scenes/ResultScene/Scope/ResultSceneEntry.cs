using System.Threading;
using Cysharp.Threading.Tasks;
using ToriStudio.Framework2D.VContainer;
using ToriStudio.MemoryRogue.Common.PackageImpl.SceneTransition;
using ToriStudio.MemoryRogue.ResultScene.Views;

namespace ToriStudio.MemoryRogue.ResultScene.Scope
{
    /// <summary>
    /// リザルトを始める。演出は、遷移の覆いが外れて画面が見えてから始める。
    /// </summary>
    public sealed class ResultSceneEntry : GameSceneEntryBase<ResultSceneTransitionDataBase>
    {
        private readonly ResultSceneViewHolder _viewHolder;
        private readonly PresenterBase _presenter;

        public ResultSceneEntry(ResultSceneViewHolder viewHolder, PresenterBase presenter, SceneEntryContext context)
            : base(context)
        {
            _viewHolder = viewHolder;
            _presenter = presenter;
        }

        protected override UniTask OnEnterAsync(CancellationToken token)
        {
            _presenter.Initialize();
            return UniTask.CompletedTask;
        }

        public override void OnRevealed()
        {
            _viewHolder.ResultView.StartShowing();
        }
    }
}
