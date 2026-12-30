using System;
using ToriStudio.MemoryRogue.Features.CardPacks;
using ToriStudio.MemoryRogue.Features.Run;

namespace ToriStudio.MemoryRogue.Editor.RunSimulation
{
    /// <summary>
    /// 決めた使い方でトークンを使う。値段・上限・抽選は、本編の CardPurchaseModel と UnitUpgradeRule にそのまま任せる。
    /// 交互に使う順番を覚えているので、1回のランに1つ作る。
    /// </summary>
    internal sealed class RunSpender
    {
        private readonly RunSimulationCondition _condition;
        private readonly RunState _run;
        private readonly RunStateUseCase _stateUseCase;
        private readonly Random _random;
        private readonly UnitUpgradeRule _upgradeRule;

        private bool _isPackNext;

        public RunSpender(
            RunSimulationCondition condition,
            RunState run,
            RunStateUseCase stateUseCase,
            Random random)
        {
            _condition = condition;
            _run = run;
            _stateUseCase = stateUseCase;
            _random = random;
            _upgradeRule = condition.Balance.CreateUnitUpgradeRule();
        }

        public void Spend()
        {
            switch (_condition.Spending)
            {
                case RunSpendingPolicy.UpgradeFirst:
                    while (TryUpgradeOnce()) { }
                    if (IsUpgradeMaxed())
                    {
                        BuyPacks(int.MaxValue);
                    }
                    break;
                case RunSpendingPolicy.PacksOnly:
                    BuyPacks(int.MaxValue);
                    break;
                case RunSpendingPolicy.Alternate:
                    SpendAlternately();
                    break;
            }
        }

        private void SpendAlternately()
        {
            while (true)
            {
                bool buysPack = _isPackNext || IsUpgradeMaxed();
                bool hasSpent = buysPack ? BuyPacks(1) : TryUpgradeOnce();
                if (!hasSpent) return;

                _isPackNext = !buysPack;
            }
        }

        private bool TryUpgradeOnce()
        {
            var hp = _upgradeRule.Hp;
            var memory = _upgradeRule.Memory;
            int maxHp = _run.Unit.MaxHp;
            int maxMemory = _run.Unit.MaxMemory;
            int tokens = _run.Token.Tokens;

            bool prefersHp = !hp.IsMaxed(maxHp) &&
                (memory.IsMaxed(maxMemory) || hp.CostOf(maxHp) <= memory.CostOf(maxMemory));
            if (prefersHp)
            {
                if (!hp.CanUpgrade(maxHp, tokens)) return false;
                _stateUseCase.ApplyUnitUpgrade(tokens - hp.CostOf(maxHp), hp.NextOf(maxHp), maxMemory);
                return true;
            }

            if (!memory.CanUpgrade(maxMemory, tokens)) return false;
            _stateUseCase.ApplyUnitUpgrade(tokens - memory.CostOf(maxMemory), maxHp, memory.NextOf(maxMemory));
            return true;
        }

        private bool IsUpgradeMaxed()
        {
            return _upgradeRule.Hp.IsMaxed(_run.Unit.MaxHp) && _upgradeRule.Memory.IsMaxed(_run.Unit.MaxMemory);
        }

        // 買えるだけ、多くても maxCount 個。1つも買えなければ false
        private bool BuyPacks(int maxCount)
        {
            var pack = _condition.Pack;
            if (pack == null) return false;

            var purchase = new CardPurchaseModel(
                new[] { pack },
                _run.Token.Tokens,
                _random,
                _condition.Balance.PackPriceMultiplier);
            int price = purchase.PriceOf(pack);
            // 値段が 0 のチップを際限なく買わない
            if (price <= 0) return false;

            int count = Math.Min(maxCount, purchase.Tokens / price);
            if (count == 0) return false;

            _stateUseCase.ApplyShopPurchase(purchase.BuyPack(pack, count), null, purchase.Tokens);
            return true;
        }
    }
}
