using ToriStudio.WindowHosting;

namespace ToriStudio.MemoryRogue.Common.PackageImpl.WindowHosting
{
    /// <summary>
    /// 共用の確認ウインドウ。生成に要るものは無く、尋ねる内容は開くたびに ConfirmShowData で渡す。
    /// </summary>
    public sealed class ConfirmDialogInitData : WindowInitData<ConfirmShowData>, ICatalogWindowData
    {
        public WindowId Id => WindowId.ConfirmDialog;
    }
}
