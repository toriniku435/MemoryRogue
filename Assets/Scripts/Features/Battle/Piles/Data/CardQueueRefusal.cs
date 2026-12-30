namespace ToriStudio.MemoryRogue.Features.Battle
{
    /// <summary>
    /// カードを積めない理由（BattleCardQueueUseCase.GetRefusal）。どう伝えるかは画面が決める。
    /// </summary>
    public enum CardQueueRefusal
    {
        // 積める
        None,
        QueueFull,
        NotEnoughMemory,
        NotEnoughTokens,
        NoHandCardToPurge,
    }
}
