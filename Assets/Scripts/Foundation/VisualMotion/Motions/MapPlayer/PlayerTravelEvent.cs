namespace ToriStudio.MemoryRogue.Foundation.VisualMotion
{
    /// <summary>
    /// PlayerTravelMotion が、進めたその回に始めたこと。飛び始めと着いたときに何をするかは外が決める。
    /// </summary>
    public enum PlayerTravelEvent
    {
        None,
        Departed,
        Arrived,
    }
}
