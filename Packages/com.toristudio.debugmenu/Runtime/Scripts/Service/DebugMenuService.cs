#if UNITY_EDITOR || DEVELOPMENT_BUILD
using System;
using System.Collections.Generic;

namespace ToriStudio.DebugMenu
{
    /// <summary>パネルに並べる項目の登録簿。登録の順に並ぶ</summary>
    internal sealed class DebugMenuService
    {
        public static readonly IDisposable EmptyRegistration = new NoRegistration();

        private readonly List<DebugMenuEntry> _entries = new List<DebugMenuEntry>();

        public IDisposable AddCommand(string label, Action action)
        {
            return Add(new DebugMenuButtonEntry(label, action, Remove));
        }

        public IDisposable AddIntCommand(string label, int defaultValue, Action<int> action)
        {
            return Add(new DebugMenuIntEntry(label, defaultValue, action, Remove));
        }

        // 押した処理の中で登録が外れることがある（シーン遷移など）ので、描く側には写しを渡す
        public DebugMenuEntry[] Snapshot()
        {
            return _entries.ToArray();
        }

        private DebugMenuEntry Add(DebugMenuEntry entry)
        {
            _entries.Add(entry);
            return entry;
        }

        private void Remove(DebugMenuEntry entry)
        {
            _entries.Remove(entry);
        }

        /// <summary>
        /// Initialize の前に足されたコマンドに返す、何もしない登録。
        /// </summary>
        private sealed class NoRegistration : IDisposable
        {
            public void Dispose()
            {
            }
        }
    }
}
#endif
