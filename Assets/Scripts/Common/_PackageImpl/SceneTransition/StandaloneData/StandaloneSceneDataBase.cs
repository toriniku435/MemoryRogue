using ToriStudio.SceneTransitions;
using ToriStudio.MemoryRogue.Common.GameData;

namespace ToriStudio.MemoryRogue.Common.PackageImpl.SceneTransition
{
    /// <summary>
    /// 起動の後、最初の画面としてそのシーンに入るとき（エディタでそのシーンを開いて再生したとき）のデータを作るアセットの基底。シーンごとに1つ作り、GameBoot.prefab に並べる。
    /// 作るデータの遷移先が SceneName と一致していること（InitialSceneDataFactoryTests が確かめる）。
    /// </summary>
    [DataCategory("単体起動データ", 120)]
    public abstract class StandaloneSceneDataBase : GameDataAsset
    {
        public abstract string SceneName { get; }

        // ほかは仮データなので、エディタと開発ビルドでだけ使う
        public virtual bool UsedInRelease => false;

        public abstract SceneTransitionData Create();
    }

    /// <summary>
    /// 型付きの基底。作るデータの型をそのシーンの遷移データに縛る。
    /// </summary>
    public abstract class StandaloneSceneDataBase<TData> : StandaloneSceneDataBase where TData : SceneTransitionData
    {
        protected abstract TData CreateData();

        public sealed override SceneTransitionData Create() => CreateData();
    }
}
