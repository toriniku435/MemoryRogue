namespace ToriStudio.MemoryRogue.Features.Statuses
{
    /// <summary>
    /// チャレンジの深い階層の敵に最初から付く性質。与える攻撃ダメージを Value 増やす。
    /// 筋力とは別の効果にしてあるのは、敵が自分で筋力を積んだときに「大きい方を残す」で打ち消し合わないようにするため。
    /// </summary>
    public class LayerBoostStatusEffect : StatusEffectBase
    {
        public const string EffectId = "LayerBoost";

        public override string Id => EffectId;

        public override bool IsTrait => true;

        public LayerBoostStatusEffect(int bonus) : base(bonus)
        {
        }

        public override int OnDealtValue(DealtValueType type, int value)
        {
            if (type != DealtValueType.AttackDamage) return value;

            // とても深い階層で大きくなるので、足してもあふれないよう int の上限で止める
            long boosted = (long)value + Value;
            return boosted > int.MaxValue ? int.MaxValue : (int)boosted;
        }
    }
}
