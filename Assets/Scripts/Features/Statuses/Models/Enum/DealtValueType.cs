namespace ToriStudio.MemoryRogue.Features.Statuses
{
    /// <summary>
    /// このユニットが生み出す値の種別（UnitStatusModel.CalculateDealtValue / IStatusEffect.OnDealtValue）。
    /// HpChangeType / StaminaChangeType が受ける側なのに対し、こちらは与える側（自分に付けるブロックなども含む）。
    /// </summary>
    public enum DealtValueType
    {
        AttackDamage,

        Block,

        Poison,

        Strength,

        Heal,

        Regeneration,
    }
}
