using ToriStudio.MemoryRogue.Features.Units;

namespace ToriStudio.MemoryRogue.Features.Statuses
{
    /// <summary>
    /// ウイルス。持ち主が自分のターンを終えるたびに Value のダメージを与える。発動しても値は減らない。
    /// </summary>
    public class PoisonStatusEffect : StatusEffectBase
    {
        public const string EffectId = "Poison";

        public override string Id => EffectId;

        public PoisonStatusEffect(int poisonValue) : base(poisonValue)
        {
        }

        public override void OnDuplicated(int value) => StackPlusOne(value);

        public override void OnTurnEnd(UnitStatusModel owner)
        {
            if (Value == 0) return;

            // 種別を渡すことで、毒用の割り込み（毒耐性など）だけが適用される
            owner.ChangeHp(HpChangeType.TakePoisonDamage, -Value);
        }
    }
}
