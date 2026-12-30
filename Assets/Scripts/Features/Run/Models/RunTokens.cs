namespace ToriStudio.MemoryRogue.Features.Run
{
    /// <summary>
    /// ラン中に持っているトークン。ステージの報酬で増え、ショップとユニット強化で減る。
    /// RunState の一部で、保存と再開は RunStateRepository がまとめて行う。
    /// </summary>
    public sealed class RunTokens
    {
        public int Tokens { get; private set; }

        // マップがこのランの初期値を配り終えたか
        public bool IsInitialized { get; private set; }

        public void Initialize(int tokens)
        {
            Tokens = tokens < 0 ? 0 : tokens;
            IsInitialized = true;
        }

        // 0以下は無視する
        public void Add(int amount)
        {
            if (amount <= 0) return;
            Tokens = Tokens > int.MaxValue - amount ? int.MaxValue : Tokens + amount;
        }

        public void Set(int tokens)
        {
            Tokens = tokens < 0 ? 0 : tokens;
        }

        // 次に始めたときに初期値を配り直す
        public void Clear()
        {
            Tokens = 0;
            IsInitialized = false;
        }
    }
}
