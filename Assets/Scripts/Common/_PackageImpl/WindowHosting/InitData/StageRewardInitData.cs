using ToriStudio.WindowHosting;

namespace ToriStudio.MemoryRogue.Common.PackageImpl.WindowHosting
{
    /// <summary>
    /// ステージの勝敗の後に出す報酬。見せる報酬は開くときに StageRewardShowData で渡す。
    /// </summary>
    public sealed class StageRewardInitData : WindowInitData<StageRewardShowData>, ICatalogWindowData
    {
        public WindowId Id => WindowId.StageReward;
    }
}
