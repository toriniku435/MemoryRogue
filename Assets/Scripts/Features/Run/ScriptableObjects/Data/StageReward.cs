using ToriStudio.MemoryRogue.Features.Cards;

namespace ToriStudio.MemoryRogue.Features.Run
{
    /// <summary>
    /// 1戦の結果として受け取るもの（トークンとカード）。負けたときの支援も同じ形で返すので、受け取る側は勝敗で型を分けなくてよい。
    /// </summary>
    public sealed class StageReward
    {
        public bool IsVictory { get; }

        public int Tokens { get; }

        // 負けたとき（と、ステージにカードが設定されていないとき）は null
        public CardData Card { get; }

        // マイニングの上乗せ（%）。Tokens はもう上乗せした後の額
        public int BonusPercent { get; }

        public StageReward(bool isVictory, int tokens, CardData card, int bonusPercent = 0)
        {
            IsVictory = isVictory;
            Tokens = tokens < 0 ? 0 : tokens;
            Card = card;
            BonusPercent = bonusPercent < 0 ? 0 : bonusPercent;
        }

        // 端数は切り捨て
        public StageReward WithTokenBonus(int percent)
        {
            if (percent <= 0) return this;

            // 大きな額に大きな割合を掛けてもあふれないよう、long で計算して int の上限で止める
            long tokens = Tokens + (long)Tokens * percent / 100;
            long bonus = (long)BonusPercent + percent;
            return new StageReward(
                IsVictory,
                tokens > int.MaxValue ? int.MaxValue : (int)tokens,
                Card,
                bonus > int.MaxValue ? int.MaxValue : (int)bonus);
        }
    }
}
