using ToriStudio.MemoryRogue.Features.Units;

namespace ToriStudio.MemoryRogue.Features.Statuses
{
    /// <summary>
    /// リジェネ。持ち主が自分のターンを終えるたびに Value だけHPを回復する（毒の裏返し）。発動しても値は減らない。
    /// </summary>
    public class RegenerationStatusEffect : StatusEffectBase
    {
        public const string EffectId = "Regeneration";

        public override string Id => EffectId;

        public RegenerationStatusEffect(int regenerationValue) : base(regenerationValue)
        {
        }

        // 毒と同じタイミングなので、両方付いていれば同じターンで相殺される
        public override void OnTurnEnd(UnitStatusModel owner)
        {
            if (Value == 0) return;

            // ワンショット回復と同じ種別を通すので、回復量を変える効果は両方に効く
            owner.ChangeHp(HpChangeType.Heal, Value);
        }
    }
}
