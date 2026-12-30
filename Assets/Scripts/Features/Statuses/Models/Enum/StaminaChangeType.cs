namespace ToriStudio.MemoryRogue.Features.Statuses
{
    /// <summary>
    /// スタミナ変動の種別（UnitStatusModel.ChangeStamina / IStatusEffect.OnStaminaChange）。
    /// 1つにまとめると ChangeHp にスタミナの種別を渡せてしまうので、HP とは enum もフックも分けてコンパイル時に弾く。
    /// </summary>
    public enum StaminaChangeType
    {
        Gain,

        Consume,
    }
}
