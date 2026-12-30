using VContainer;
using ToriStudio.Framework2D.VContainer;
using ToriStudio.MemoryRogue.Common.PackageImpl.SoundPlayback;

namespace ToriStudio.MemoryRogue.Common.PackageImpl.SceneTransition
{
    /// <summary>
    /// このゲームのシーンの Entry の基底。入り終えたら遷移データの曲を鳴らす（GameSceneLifetimeScope が TEntry をこれに限るので、どのシーンも飛ばせない）。
    /// OnEnterAsync が済んでから鳴らすのは、シーンを作る途中で失敗したときに曲だけ切り替わらないようにするため。
    /// </summary>
    public abstract class GameSceneEntryBase<TData> : SceneEntryBase
        where TData : GameSceneTransitionData
    {
        private readonly IObjectResolver _resolver;

        protected GameSceneEntryBase(SceneEntryContext context)
            : base(context)
        {
            _resolver = context.Resolver;
        }

        // 派生のコンストラクタを変えないよう、曲と鳴らし先はコンテナから引く（どちらもスコープの基底とルートが必ず登録している）
        protected sealed override void OnEntered()
        {
            _resolver.Resolve<SoundPlayer>().PlayBgm(_resolver.Resolve<TData>().Bgm);
        }
    }
}
