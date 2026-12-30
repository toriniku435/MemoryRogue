using System.Threading;
using Cysharp.Threading.Tasks;
using ToriStudio.Framework2D.VContainer;
using ToriStudio.MemoryRogue.Common.PackageImpl.SceneTransition;
using ToriStudio.MemoryRogue.TitleScene.Presenters;
using ToriStudio.MemoryRogue.TitleScene.Services;
using ToriStudio.MemoryRogue.TitleScene.Views;

namespace ToriStudio.MemoryRogue.TitleScene.Scope
{
    /// <summary>
    /// タイトルを始める。ウインドウを作ってからモードのボタンをつなぎ、見えたらロゴを揺らす。
    /// </summary>
    public sealed class TitleSceneEntry : GameSceneEntryBase<TitleSceneTransitionData>
    {
        private readonly TitleSceneViewHolder _viewHolder;
        private readonly TitleWindowService _windowService;
        private readonly TitleModePresenter _modePresenter;

        public TitleSceneEntry(
            TitleSceneViewHolder viewHolder,
            TitleWindowService windowService,
            TitleModePresenter modePresenter,
            SceneEntryContext context)
            : base(context)
        {
            _viewHolder = viewHolder;
            _windowService = windowService;
            _modePresenter = modePresenter;
        }

        protected override async UniTask OnEnterAsync(CancellationToken token)
        {
            await _windowService.CreateWindowsAsync(token);
            _modePresenter.Initialize();
        }

        public override void OnRevealed()
        {
            _viewHolder.LogoGlitch.Play();
        }
    }
}
