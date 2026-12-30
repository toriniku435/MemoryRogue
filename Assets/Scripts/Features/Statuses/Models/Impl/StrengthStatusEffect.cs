namespace ToriStudio.MemoryRogue.Features.Statuses
{
    /// <summary>
    /// 筋力。与える攻撃ダメージを Value 増やす。相手の被ダメージではなく攻撃側に付くので、
    /// 対象が何体いても攻撃1回につき1度だけ乗る。
    /// </summary>
    public class StrengthStatusEffect : StatusEffectBase
    {
        public const string EffectId = "Strength";

        public override string Id => EffectId;

        public StrengthStatusEffect(int strengthValue) : base(strengthValue)
        {
        }

        public override void OnDuplicated(int value) => StackPlusOne(value);

        public override int OnDealtValue(DealtValueType type, int value)
        {
            if (type != DealtValueType.AttackDamage) return value;

            return value + Value;
        }
    }
}
