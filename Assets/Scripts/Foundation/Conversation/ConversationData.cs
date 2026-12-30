using System;
using System.Collections.Generic;
using UnityEngine;
using ToriStudio.MemoryRogue.Foundation.GameData;

namespace ToriStudio.MemoryRogue.Foundation.Conversation
{
    /// <summary>
    /// 会話1回分（話し手と台詞の行）。どの会話をいつ流すかは CampaignData と StageData が持ち、コードには会話の文は無い。
    /// </summary>
    [CreateAssetMenu(fileName = "NewConversation", menuName = "Campaign/Conversation")]
    [DataCategory("会話", 60)]
    public sealed class ConversationData : GameDataAsset
    {
        [SerializeField] private string _id;
        [SerializeField] private ConversationLine[] _lines = new ConversationLine[0];

        public string Id => _id;

        public IReadOnlyList<ConversationLine> Lines => _lines ?? new ConversationLine[0];

        public bool HasLines => _lines != null && _lines.Length > 0;
    }

    /// <summary>
    /// 会話の1行（話し手と、その台詞）。
    /// </summary>
    [Serializable]
    public sealed class ConversationLine
    {
        [SerializeField] private string _speaker;
        [SerializeField][TextArea(2, 5)] private string _text;

        public string Speaker => _speaker;
        public string Text => _text;
    }
}
