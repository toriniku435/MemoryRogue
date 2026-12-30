using System.Threading;
using Cysharp.Threading.Tasks;
using ToriStudio.Framework2D.VContainer;

namespace Framework2DSample
{
    /// <summary>
    /// タイトルが始まる順番。OnEnterAsync が終わるまで遷移の覆いは外れない
    /// </summary>
    public sealed class TitleEntry : SceneEntryBase
    {
        private readonly TitlePresenter _presenter;

        public TitleEntry(SceneEntryContext context, TitlePresenter presenter)
            : base(context)
        {
            _presenter = presenter;
        }

        protected override UniTask OnEnterAsync(CancellationToken token)
        {
            _presenter.Initialize();
            return UniTask.CompletedTask;
        }

        public override void OnRevealed()
        {
        }
    }
}
