using System;

namespace ToriStudio.MemoryRogue.MapScene.RunRule
{
    /// <summary>
    /// マップでのラン（RunRule）がほかのモジュールに聞くこと。Func で受け取り、中身を埋めるのは Scope の MapModuleWiring。
    /// </summary>
    public sealed class MapRunRuleConnections
    {
        // その間は保存しない
        public Func<bool> IsInMapWalkthrough { get; }

        public MapRunRuleConnections(Func<bool> isInMapWalkthrough)
        {
            IsInMapWalkthrough = isInMapWalkthrough;
        }
    }
}
