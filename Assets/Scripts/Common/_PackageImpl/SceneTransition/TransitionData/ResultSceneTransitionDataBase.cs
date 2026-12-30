using ToriStudio.MemoryRogue.Common.PackageImpl.SoundPlayback;

namespace ToriStudio.MemoryRogue.Common.PackageImpl.SceneTransition
{
    /// <summary>
    /// リザルトへの入り方（ストーリーの成績とチャレンジの結果）の共通の基底。
    /// スコープはシーンごとに1つの型しか受け取らないので、2種類をこの型でまとめて受け、中で型を見て分ける。
    /// </summary>
    public abstract class ResultSceneTransitionDataBase : GameSceneTransitionData
    {
        protected ResultSceneTransitionDataBase()
            : base(SceneName.Result, BgmId.Title)
        {
        }
    }
}
