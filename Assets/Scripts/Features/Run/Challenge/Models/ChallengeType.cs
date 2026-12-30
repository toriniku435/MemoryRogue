namespace ToriStudio.MemoryRogue.Features.Run.Challenge
{
    /// <summary>
    /// タイトルの「チャレンジ」で選べるもの。階層数は ChallengeCatalog が決める。
    /// セーブには名前で残すので、並びを変えても古いデータは読める。
    /// </summary>
    public enum ChallengeType
    {
        Normal,
        Hard,
        Master,
        Endless,
    }
}
