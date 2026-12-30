using System;

namespace ToriStudio.MemoryRogue.Features.Run
{
    /// <summary>
    /// ユニット強化の1項目（最大HP、メモリー上限）の決まり。今の値から、段・次の値・次の1段の値段・上げられるかを答える。
    /// 今の値もトークンも持たない（それは RunState と、強化のウインドウの仮の状態）。
    /// </summary>
    public sealed class UpgradeStatRule
    {
        // 強化していないときの値（段の数え始め）
        private readonly int _baseValue;

        public int Step { get; }
        public int Limit { get; }
        public int BaseCost { get; }
        public int CostPerLevel { get; }

        public int MaxLevel => LevelOf(Limit);

        public UpgradeStatRule(int baseValue, int step, int limit, int baseCost, int costPerLevel)
        {
            _baseValue = baseValue;
            Step = Math.Max(1, step);
            Limit = limit;
            BaseCost = baseCost;
            CostPerLevel = costPerLevel;
        }

        public int LevelOf(int value) => Math.Max(0, (value - _baseValue) / Step);

        public int NextOf(int value) => value + Step;

        public bool IsMaxed(int value) => NextOf(value) > Limit;

        public int CostOf(int value) => BaseCost + CostPerLevel * LevelOf(value);

        public bool CanUpgrade(int value, int tokens) => !IsMaxed(value) && tokens >= CostOf(value);
    }
}
