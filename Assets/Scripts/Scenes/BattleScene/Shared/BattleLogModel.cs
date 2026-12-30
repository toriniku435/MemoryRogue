using System.Collections.Generic;
using R3;

namespace ToriStudio.MemoryRogue.BattleScene.Shared
{
    /// <summary>
    /// この戦闘で起きたことの記録。増える一方で消えない（ログウインドウでいつでも振り返れるように）。
    /// 書くのは司令塔の側（Scope の BattleLogRecorder）だけで、持つのは BattleModuleFactory。読んで文章にするのは Monitor
    /// </summary>
    public sealed class BattleLogModel
    {
        private readonly List<BattleLogEntry> _entries = new List<BattleLogEntry>();

        private readonly Subject<BattleLogEntry> _added = new Subject<BattleLogEntry>();
        public Observable<BattleLogEntry> Added => _added;

        public IReadOnlyList<BattleLogEntry> Entries => _entries;

        public void Add(BattleLogEntry entry)
        {
            if (entry == null) return;
            _entries.Add(entry);
            _added.OnNext(entry);
        }
    }
}
