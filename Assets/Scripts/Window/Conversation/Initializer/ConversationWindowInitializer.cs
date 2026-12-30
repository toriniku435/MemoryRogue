using UnityEngine;
using ToriStudio.WindowHosting;
using ToriStudio.MemoryRogue.Common.PackageImpl.WindowHosting;
using ToriStudio.MemoryRogue.Window.Conversation.Presenters;
using ToriStudio.MemoryRogue.Window.Conversation.Views;

namespace ToriStudio.MemoryRogue.Window.Conversation.Initializer
{
    /// <summary>
    /// 会話（ConversationWindow.prefab）のコンポジションルート。Presenter を作るだけ。
    /// </summary>
    public sealed class ConversationWindowInitializer : WindowInitializerBase<ConversationInitData, ConversationPresenter>
    {
        [SerializeField] private ConversationWindowView _view;

        protected override ConversationPresenter Initialize(ConversationInitData data)
        {
            return new ConversationPresenter(_view);
        }
    }
}
