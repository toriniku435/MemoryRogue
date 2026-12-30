using System;
using ToriStudio.WindowHosting;
using ToriStudio.MemoryRogue.Common.Conversation;

namespace ToriStudio.MemoryRogue.Common.PackageImpl.WindowHosting
{
    /// <summary>
    /// 会話のウインドウを開くときに渡すもの: 流す会話と、読み終えたら呼ぶもの。
    /// </summary>
    public sealed class ConversationShowData : WindowShowData
    {
        public ConversationData Data { get; }
        public Action OnFinished { get; }

        public ConversationShowData(ConversationData data, Action onFinished)
        {
            Data = data;
            OnFinished = onFinished;
        }
    }
}
