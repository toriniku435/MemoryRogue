using System.Threading;
using Cysharp.Threading.Tasks;
using ToriStudio.Framework2D.VContainer;
using ToriStudio.MemoryRogue.Common.Logging;
using ToriStudio.MemoryRogue.Common.PackageImpl.SceneTransition;
using ToriStudio.MemoryRogue.EndingScene.Presenters;

namespace ToriStudio.MemoryRogue.EndingScene.Scope
{
    /// <summary>
    /// エンディングを始める。ルートの出し分けができるまでは、どのルートかをログに出すだけ。
    /// </summary>
    public sealed class EndingSceneEntry : GameSceneEntryBase<EndingSceneTransitionData>
    {
        private readonly EndingSceneTransitionData _data;
        private readonly EndingPresenter _presenter;

        public EndingSceneEntry(EndingSceneTransitionData data, EndingPresenter presenter, SceneEntryContext context)
            : base(context)
        {
            _data = data;
            _presenter = presenter;
        }

        protected override UniTask OnEnterAsync(CancellationToken token)
        {
            GameLog.Info($"--- エンディング（ルート{_data.Result.Route} / ランク{_data.Result.Rank}）---");
            _presenter.Initialize();
            return UniTask.CompletedTask;
        }

        public override void OnRevealed()
        {
        }
    }
}
