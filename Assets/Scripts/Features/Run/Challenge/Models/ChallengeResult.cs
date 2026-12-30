namespace ToriStudio.MemoryRogue.Features.Run.Challenge
{
    /// <summary>
    /// チャレンジ1回分の結果。記録したときに ClearRecords が組み立て、リザルトへそのまま渡る。読む側は計算しない。
    /// </summary>
    public sealed class ChallengeResult
    {
        public ChallengeType Challenge { get; }

        // 1始まり。踏破したなら最後の階層
        public int ReachedLayer { get; }

        public bool IsCleared { get; }

        // 今回を含めた
        public int BestLayer { get; }

        public bool IsNewRecord { get; }

        public ChallengeResult(
            ChallengeType challenge,
            int reachedLayer,
            bool isCleared,
            int bestLayer,
            bool isNewRecord)
        {
            Challenge = challenge;
            ReachedLayer = reachedLayer;
            IsCleared = isCleared;
            BestLayer = bestLayer;
            IsNewRecord = isNewRecord;
        }
    }
}
