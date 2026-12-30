using ToriStudio.WindowHosting;

namespace ToriStudio.MemoryRogue.Common.PackageImpl.WindowHosting
{
    /// <summary>
    /// 戦闘全体のログ。読み口は開くたびに BattleLogShowData で渡す。
    /// </summary>
    public sealed class BattleLogInitData : WindowInitData<BattleLogShowData>, ICatalogWindowData
    {
        public WindowId Id => WindowId.BattleLog;
    }
}
