namespace ToriStudio.MemoryRogue.Features.Run
{
    /// <summary>
    /// ユニット強化の決まり。最大HPとメモリー上限を、それぞれトークンを払って1段ずつ上げる。
    /// 数値は RunBalance が持ち、CreateUnitUpgradeRule でこの形にして渡す。
    /// </summary>
    public sealed class UnitUpgradeRule
    {
        public UpgradeStatRule Hp { get; }

        public UpgradeStatRule Memory { get; }

        public UnitUpgradeRule(UpgradeStatRule hp, UpgradeStatRule memory)
        {
            Hp = hp;
            Memory = memory;
        }
    }
}
