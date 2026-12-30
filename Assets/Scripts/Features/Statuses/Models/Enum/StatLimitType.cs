namespace ToriStudio.MemoryRogue.Features.Statuses
{
    /// <summary>
    /// 状態効果が変えられる「上限・回数」の種別（UnitStatusModel.CalculateLimit / IStatusEffect.OnStatLimit）。
    /// HP・スタミナの増減や与える値とは別の量なので、フックも別にしてある。
    /// </summary>
    public enum StatLimitType
    {
        MaxStamina,

        // ターン開始時に引く手札の数
        HandSize,

        // 0 なら行動しない
        ActionCount,

        // 既定は1回（マルチスレッド）
        CardRepeat,

        // 引く手札の頭打ち（既定は int.MaxValue）。HandSize は最低1に丸められるが、これはその後に掛かるので 0 にできる
        DrawCap,
    }
}
