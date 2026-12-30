using System.Threading;
using Cysharp.Threading.Tasks;
using ToriStudio.Framework2D.VContainer;

namespace Framework2DSample
{
    /// <summary>
    /// 遊ぶ画面が始まる順番。ウインドウが揃うまで覆いの下で待ち、時計は画面が見えてから動かす
    /// </summary>
    public sealed class PlayEntry : SceneEntryBase
    {
        private readonly PlayWindowService _windowService;
        private readonly PlayPresenter _presenter;

        public PlayEntry(SceneEntryContext context, PlayWindowService windowService, PlayPresenter presenter)
            : base(context)
        {
            _windowService = windowService;
            _presenter = presenter;
        }

        protected override async UniTask OnEnterAsync(CancellationToken token)
        {
            await _windowService.CreateWindowsAsync(token);
            _presenter.Initialize();
        }

        public override void OnRevealed()
        {
            _presenter.StartRound();
        }
    }
}
