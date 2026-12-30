namespace ToriStudio.Tutorials
{
    /// <summary>
    /// 吹き出しを出す側。どう置くかは表示（ITutorialView）が決める。
    /// </summary>
    public enum TutorialBubbleSide
    {
        // 下 → 上 → 右 → 左の順に空いている側を選ぶ
        Auto,
        Above,
        Below,
        Left,
        Right,
    }
}
