using ToriStudio.WindowHosting;

namespace ToriStudio.MemoryRogue.Common.PackageImpl.WindowHosting
{
    /// <summary>
    /// 会話パート。流す会話は開くときに ConversationShowData で渡す。
    /// </summary>
    public sealed class ConversationInitData : WindowInitData<ConversationShowData>, ICatalogWindowData
    {
        public WindowId Id => WindowId.Conversation;
    }
}
