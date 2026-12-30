using R3;
using ToriStudio.MemoryRogue.Features.Run;

namespace ToriStudio.MemoryRogue.Window.UnitUpgrade.Models
{
    /// <summary>
    /// ユニット強化のウインドウを開いてから閉じるまでの状態。上げた分は仮で（Tokens / Hp / Memory）、Apply で確定する（Applied*）。
    /// 値段・上限・段は UnitUpgradeRule に聞くので、ボタンの活性と実際の強化がズレない。
    /// </summary>
    public sealed class UnitUpgradeModel
    {
        private readonly UnitUpgradeRule _rule;

        private readonly Subject<Unit> _changed = new Subject<Unit>();
        public Observable<Unit> Changed => _changed;

        public int Tokens { get; private set; }

        public int Hp { get; private set; }

        public int Memory { get; private set; }

        public int AppliedTokens { get; private set; }
        public int AppliedHp { get; private set; }
        public int AppliedMemory { get; private set; }

        public bool IsDirty => Hp != AppliedHp || Memory != AppliedMemory;

        public int NextHp => _rule.Hp.NextOf(Hp);
        public int NextMemory => _rule.Memory.NextOf(Memory);

        public int HpLevel => _rule.Hp.LevelOf(Hp);
        public int HpMaxLevel => _rule.Hp.MaxLevel;
        public int MemoryLevel => _rule.Memory.LevelOf(Memory);
        public int MemoryMaxLevel => _rule.Memory.MaxLevel;

        public bool IsHpMaxed => _rule.Hp.IsMaxed(Hp);
        public bool IsMemoryMaxed => _rule.Memory.IsMaxed(Memory);

        public int HpCost => _rule.Hp.CostOf(Hp);
        public int MemoryCost => _rule.Memory.CostOf(Memory);

        public bool CanUpgradeHp => _rule.Hp.CanUpgrade(Hp, Tokens);
        public bool CanUpgradeMemory => _rule.Memory.CanUpgrade(Memory, Tokens);

        public UnitUpgradeModel(int tokens, int hp, int memory, UnitUpgradeRule rule)
        {
            Tokens = AppliedTokens = tokens;
            Hp = AppliedHp = hp;
            Memory = AppliedMemory = memory;
            _rule = rule;
        }

        // 確定するものが無ければ false
        public bool Apply()
        {
            if (!IsDirty) return false;
            AppliedTokens = Tokens;
            AppliedHp = Hp;
            AppliedMemory = Memory;
            _changed.OnNext(Unit.Default);
            return true;
        }

        public void Discard()
        {
            if (!IsDirty) return;
            Tokens = AppliedTokens;
            Hp = AppliedHp;
            Memory = AppliedMemory;
            _changed.OnNext(Unit.Default);
        }

        public bool TryUpgradeHp()
        {
            if (!CanUpgradeHp) return false;
            Tokens -= HpCost;
            Hp = NextHp;
            _changed.OnNext(Unit.Default);
            return true;
        }

        public bool TryUpgradeMemory()
        {
            if (!CanUpgradeMemory) return false;
            Tokens -= MemoryCost;
            Memory = NextMemory;
            _changed.OnNext(Unit.Default);
            return true;
        }
    }
}
