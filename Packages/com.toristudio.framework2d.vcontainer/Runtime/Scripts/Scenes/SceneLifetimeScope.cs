using UnityEngine;
using VContainer;
using VContainer.Unity;
using ToriStudio.SceneTransitions;

namespace ToriStudio.Framework2D.VContainer
{
    /// <summary>
    /// シーンのスコープ。型引数がそのシーンへの入り方（TData）、組み立てたあと始めるもの（TEntry）、Presenter が使う View の参照（TViewHolder）。
    /// 遷移データは LifetimeScopeSceneEnterHook が SceneTransitionData として積むので、ここで TData として引けるようにする。シーンへ入る手順（SceneEnterSequence）は入口として登録する。
    /// アプリの全シーンに共通の登録は中間の基底が ConfigureShared を sealed で書き、シーン固有の登録は ConfigureScene。スコープは登録するだけで、入り終わった後のことは Entry の基底（SceneEntryBase.OnEntered）が持つ
    /// </summary>
    public abstract class SceneLifetimeScope<TData, TEntry, TViewHolder> : SceneLifetimeScopeBase
        where TData : SceneTransitionData
        where TEntry : SceneEntryBase
        where TViewHolder : ViewHolderBase
    {
        [Header("View")]
        [Tooltip("Presenter が使う View の参照")]
        [SerializeField] private TViewHolder _viewHolder;

        protected TViewHolder ViewHolder => _viewHolder;

        protected sealed override void Configure(IContainerBuilder builder)
        {
            builder.Register(ResolveData, Lifetime.Scoped);
            builder.RegisterInstance(_viewHolder);
            builder.Register<TEntry>(Lifetime.Scoped).As<ISceneEntry>();
            builder.Register(CreateEntryContext, Lifetime.Scoped);
            builder.RegisterEntryPoint<SceneEnterSequence<TData>>();
            ConfigureShared(builder);
            ConfigureScene(builder);
        }

        protected virtual void ConfigureShared(IContainerBuilder builder)
        {
        }

        protected abstract void ConfigureScene(IContainerBuilder builder);

        private TData ResolveData(IObjectResolver resolver) => (TData)resolver.Resolve<SceneTransitionData>();

        private SceneEntryContext CreateEntryContext(IObjectResolver resolver) => new SceneEntryContext(
            ScreenSheet,
            resolver);
    }
}
