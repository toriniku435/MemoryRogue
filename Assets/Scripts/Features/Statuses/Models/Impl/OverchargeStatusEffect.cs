using System;

namespace ToriStudio.MemoryRogue.Features.Statuses
{
    /// <summary>
    /// 最大HPを超えた回復の溜まり（オーバーチャージ）。溜めるのも減らすのも UnitStatusModel.ChangeHp が行い、ダメージは
    /// すべての割り込みの後、HPより先にこれから減る。割り込みの中で減らさないのは、ブロックより後という順番を付いた順に左右させないため。
    /// </summary>
    public class OverchargeStatusEffect : StatusEffectBase
    {
        public const string EffectId = "Overcharge";

        // 最大HPに対する割合
        public const int CapPercent = 30;

        // これだけ溜まるごとに、与える攻撃ダメージが1増える
        public const int AmountPerBonus = 5;

        private readonly int _maxValue;

        public override string Id => EffectId;
        public override int MaxValue => _maxValue;

        public OverchargeStatusEffect(int amount, int maxHp) : base(0)
        {
            _maxValue = Math.Max(0, maxHp * CapPercent / 100);
            Value = Math.Min(Math.Max(0, amount), _maxValue);
        }

        // ブロックと同じく、溜まるほど意味があるので加算する（上限で頭打ち）。
        // 上限は最初に付いたときの最大HPで決まる（戦闘中に最大HPは変わらない）
        public override void OnDuplicated(int value)
        {
            if (value <= 0) return;
            Value = value > MaxValue - Value ? MaxValue : Value + value;
        }

        public override int OnDealtValue(DealtValueType type, int value)
        {
            if (type != DealtValueType.AttackDamage || value <= 0) return value;
            return value + Value / AmountPerBonus;
        }

        // 尽きたら期限切れにする（ブロックと同じく次の掃除で外れる）
        public int Absorb(int damage)
        {
            if (damage <= 0) return 0;

            int absorbed = Math.Min(Value, damage);
            Value -= absorbed;
            if (Value == 0)
            {
                IsExpired = true;
            }
            return absorbed;
        }
    }
}
