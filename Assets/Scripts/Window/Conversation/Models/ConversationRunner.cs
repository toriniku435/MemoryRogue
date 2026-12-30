namespace ToriStudio.MemoryRogue.Window.Conversation.Models
{
    /// <summary>
    /// 会話をどこまで読んだか。行の数だけを知っていて、次へ進めると読み終わったかを返す。
    /// </summary>
    public sealed class ConversationRunner
    {
        private readonly int _count;

        public int Index { get; private set; }

        // 行が無ければ最初から読み終わり
        public bool IsFinished => Index >= _count;

        public ConversationRunner(int count)
        {
            _count = count < 0 ? 0 : count;
            Index = 0;
        }

        public bool Next()
        {
            if (IsFinished) return false;
            Index++;
            return !IsFinished;
        }
    }
}
