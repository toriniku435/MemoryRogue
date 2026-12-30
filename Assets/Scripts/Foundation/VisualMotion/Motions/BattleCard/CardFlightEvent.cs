namespace ToriStudio.MemoryRogue.Foundation.VisualMotion
{
    /// <summary>
    /// CardFlightMotion が、進めたその回に終えたこと。終わって何をするか（押せるように戻す、使い回しに返すなど）は View が決める。
    /// </summary>
    public enum CardFlightEvent
    {
        None,
        Entered,
        Exited,
    }
}
