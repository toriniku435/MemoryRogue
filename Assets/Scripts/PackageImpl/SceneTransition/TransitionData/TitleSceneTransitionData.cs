using ToriStudio.MemoryRogue.Foundation.Sound;

namespace ToriStudio.MemoryRogue.PackageImpl.SceneTransition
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
