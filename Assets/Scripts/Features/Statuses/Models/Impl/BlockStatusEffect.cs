using System;

namespace ToriStudio.MemoryRogue.Features.Statuses
{
    /// <summary>
    /// ブロック。受ける攻撃ダメージを値の分だけ相殺し、削られて尽きたら期限切れになる。
    /// </summary>
    public class BlockStatusEffect : StatusEffectBase
    {
        public const string EffectId = "Block";

        public override string Id => EffectId;
        public override int MaxValue => 999;

        public BlockStatusEffect(int blockValue) : base(blockValue)
        {
        }

        // 積み増してこそ意味があるので、既定（大きい方を残す）ではなく加算し、MaxValue で頭打ちにする
        public override void OnDuplicated(int value)
        {
            // 桁あふれを避けるため、加算してから比較せず残り幅と比較する
            Value = value > MaxValue - Value ? MaxValue : Value + value;
        }

        // リフレクションの消費。尽きたら期限切れにする
        public int Spend(int amount)
        {
            if (amount <= 0) return 0;

            int spent = Math.Min(Value, amount);
            Value -= spent;
            if (Value == 0)
            {
                IsExpired = true;
            }
            return spent;
        }

        // value はHP変動量なのでダメージはマイナス
        public override int OnHpChange(HpChangeType type, int value)
        {
            if (type != HpChangeType.TakeAttackDamage) return value;
            if (value >= 0) return value;

            int damage = -value;
            int absorbed = Math.Min(Value, damage);

            Value -= absorbed;
            if (Value == 0)
            {
                IsExpired = true;
            }

            return -(damage - absorbed);
        }
    }
}
