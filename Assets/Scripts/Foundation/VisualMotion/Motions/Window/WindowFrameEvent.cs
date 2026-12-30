namespace ToriStudio.MemoryRogue.Foundation.VisualMotion
{
    /// <summary>
    /// WindowFrameMotion が、進めたその回に始めた・終えたこと。粒を散らす、隠して知らせる、といった後始末は View が決める。
    /// </summary>
    public enum WindowFrameEvent
    {
        None,
        Vanishing,
        Closed,
    }
}
