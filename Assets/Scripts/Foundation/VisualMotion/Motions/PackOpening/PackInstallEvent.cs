using System;

namespace ToriStudio.MemoryRogue.Foundation.VisualMotion
{
    /// <summary>
    /// PackInstallMotion が、進めたその回に起こしたこと（重なることがある）。音と、終わった後の続きは View が決める。
    /// </summary>
    [Flags]
    public enum PackInstallEvent
    {
        None = 0,
        Inserted = 1,
        PromotedToRare = 1 << 1,
        PromotedToEpic = 1 << 2,
        Released = 1 << 3,
        Finished = 1 << 4,
    }
}
