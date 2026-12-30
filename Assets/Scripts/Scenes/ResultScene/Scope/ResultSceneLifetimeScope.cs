using System;
using VContainer;
using ToriStudio.Framework2D.VContainer;
using ToriStudio.MemoryRogue.PackageImpl.SceneTransition;
using ToriStudio.MemoryRogue.ResultScene.Presenters;
using ToriStudio.MemoryRogue.ResultScene.Views;

namespace ToriStudio.MemoryRogue.ResultScene.Scope
{
    /// <summary>
    /// リザルトのコンポジションルート。遷移データの型で Presenter を選ぶ（ストーリーは ResultPresenter、チャレンジは ChallengeResultPresenter）。
    /// チャレンジの記録は送る側で済んでいる。
    /// </summary>
    public sealed class ResultSceneLifetimeScope : GameSceneLifetimeScope<ResultSceneTransitionDataBase, ResultSceneEntry, ResultSceneViewHolder>
    {
        protected override void ConfigureScene(IContainerBuilder builder)
        {
            builder.Register(CreatePresenter, Lifetime.Scoped);
        }

        private PresenterBase CreatePresenter(IObjectResolver resolver)
        {
            var sceneNavigator = resolver.Resolve<ISceneNavigator>();
            switch (resolver.Resolve<ResultSceneTransitionDataBase>())
            {
                case ResultSceneTransitionData story:
                    return new ResultPresenter(ViewHolder, story.Result, sceneNavigator);
                case ChallengeResultTransitionData challenge:
                    return new ChallengeResultPresenter(ViewHolder, challenge.Result, sceneNavigator);
                default:
                    throw new ArgumentOutOfRangeException(nameof(resolver), "リザルトの種類が増えたら、ここに足す");
            }
        }
    }
}
