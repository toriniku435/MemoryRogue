using ToriStudio.WindowHosting;

namespace ToriStudio.MemoryRogue.Common.PackageImpl.WindowHosting
{
    /// <summary>
    /// ファーストビルド（開けたパックの開封）。見せるカードは開くときに FirstBuildShowData で渡す。
    /// </summary>
    public sealed class FirstBuildInitData : WindowInitData<FirstBuildShowData>, ICatalogWindowData
    {
        public WindowId Id => WindowId.FirstBuild;
    }
}
