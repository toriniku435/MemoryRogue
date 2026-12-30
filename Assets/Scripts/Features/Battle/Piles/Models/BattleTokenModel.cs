namespace ToriStudio.MemoryRogue.Features.Battle
{
    /// <summary>
    /// 戦闘中に使えるトークン（トークンを払うカード用）と、この戦闘で払った分。いつ払い・返すかはユースケースが決める。
    /// 払った分は負けても戻らない
    /// </summary>
    public sealed class BattleTokenModel
    {
        public int Tokens { get; private set; }
        public int Spent { get; private set; }

        public BattleTokenModel(int tokens)
        {
            Tokens = tokens < 0 ? 0 : tokens;
        }

        public bool CanPay(int cost) => cost <= Tokens;

        public void Pay(int cost)
        {
            if (cost <= 0) return;
            Tokens -= cost;
            Spent += cost;
        }

        public void Refund(int cost)
        {
            if (cost <= 0) return;
            Tokens += cost;
            Spent -= cost;
        }
    }
}
