namespace ToriStudio.MemoryRogue.Features.Statuses
{
    /// <summary>
    /// 実行し終えたカードの行き先。行き先を変える効果が重なったときは、効果ごとにどれより強いかを決めて返す（パージは戻すより強い）。
    /// </summary>
    public enum CardDestination
    {
        Discard,

        // ループバック
        ReturnToHand,

        // この戦闘の間、山札に戻ってこない
        Purge,
    }
}
