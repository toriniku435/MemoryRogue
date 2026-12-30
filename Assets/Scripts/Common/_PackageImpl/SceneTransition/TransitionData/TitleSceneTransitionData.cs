using ToriStudio.MemoryRogue.Common.PackageImpl.SoundPlayback;

namespace ToriStudio.MemoryRogue.Common.PackageImpl.SceneTransition
{
    /// <summary>
    /// タイトルへ戻る。タイトルは中断データやクリア記録をセーブから読むので、中身は持たない。
    /// </summary>
    public sealed class TitleSceneTransitionData : GameSceneTransitionData
    {
        public TitleSceneTransitionData()
            : base(SceneName.Title, BgmId.Title)
        {
        }
    }
}
