using VContainer;
using ToriStudio.Framework2D.VContainer;
using ToriStudio.MemoryRogue.Common.AssetLoading;

namespace ToriStudio.MemoryRogue.Common.PackageImpl.SceneTransition
{
    /// <summary>
    /// このゲームのシーンのスコープ。どのシーンにも、常駐させない重いアセットを読む AssetLoader を登録する（読んだものはシーンを出るときにコンテナが解放する）。
    /// Entry は GameSceneEntryBase に限る（入り終えたらそれが遷移データの曲を鳴らす）。
    /// </summary>
    public abstract class GameSceneLifetimeScope<TData, TEntry, TViewHolder> : SceneLifetimeScope<TData, TEntry, TViewHolder>
        where TData : GameSceneTransitionData
        where TEntry : GameSceneEntryBase<TData>
        where TViewHolder : ViewHolderBase
    {
        protected sealed override void ConfigureShared(IContainerBuilder builder)
        {
            builder.Register<AssetLoader>(Lifetime.Scoped);
        }
    }
}
