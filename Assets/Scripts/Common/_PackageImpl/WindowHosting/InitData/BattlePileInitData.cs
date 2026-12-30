using ToriStudio.WindowHosting;

namespace ToriStudio.MemoryRogue.Common.PackageImpl.WindowHosting
{
    /// <summary>
    /// 捨て札・パージの中身の一覧。どちらの山の何を見せるかは、開くたびに BattlePileShowData で渡す。
    /// </summary>
    public sealed class BattlePileInitData : WindowInitData<BattlePileShowData>, ICatalogWindowData
    {
        public WindowId Id => WindowId.BattlePile;
    }
}
