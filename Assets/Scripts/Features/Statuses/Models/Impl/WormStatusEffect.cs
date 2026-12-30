using ToriStudio.MemoryRogue.Features.Units;

namespace ToriStudio.MemoryRogue.Features.Statuses
{
    /// <summary>
    /// ワーム。持ち主が自分のターンを終えるたびに、Value と持ち主のブロックの半分を合わせたダメージを与える（守りを固めるほど重い）。
    /// ウイルスと同じ TakePoisonDamage なのでブロックでは防げず（減りもしない）、ウイルスとは別の効果なので両方同時に付く。
    /// </summary>
    public class WormStatusEffect : StatusEffectBase
    {
        public const string EffectId = "Worm";

        // そのまま足すと守りの厚い敵に強すぎたので半分にしている
        public const int BlockRatePercent = 50;

        public override string Id => EffectId;

        public WormStatusEffect(int value) : base(value)
        {
        }

        public override void OnDuplicated(int value) => StackPlusOne(value);

        public override void OnTurnEnd(UnitStatusModel owner)
        {
            int damage = Value + owner.StatusEffects.BlockValue * BlockRatePercent / 100;
            if (damage <= 0) return;

            owner.ChangeHp(HpChangeType.TakePoisonDamage, -damage);
        }
    }
}
