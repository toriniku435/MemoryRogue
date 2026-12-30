#if UNITY_EDITOR || DEVELOPMENT_BUILD
using System;
using System.Collections.Generic;
using UnityEngine;

namespace ToriStudio.DebugMenu
{
    /// <summary>パネルの1行。Dispose で登録簿から外れる</summary>
    internal abstract class DebugMenuEntry : IDisposable
    {
        internal const float RowHeight = 56f;

        private readonly Action<DebugMenuEntry> _onDispose;

        protected DebugMenuEntry(Action<DebugMenuEntry> onDispose)
        {
            _onDispose = onDispose;
        }

        // 1行ぶん IMGUI で描く。押されて実行したら true
        public abstract bool Draw(GUIStyle buttonStyle, GUIStyle fieldStyle);

        public void Dispose()
        {
            _onDispose?.Invoke(this);
        }
    }

    /// <summary>押すと処理を呼ぶボタンの行</summary>
    internal sealed class DebugMenuButtonEntry : DebugMenuEntry
    {
        private readonly string _label;
        private readonly Action _action;

        public DebugMenuButtonEntry(string label, Action action, Action<DebugMenuEntry> onDispose) : base(onDispose)
        {
            _label = label;
            _action = action;
        }

        public override bool Draw(GUIStyle buttonStyle, GUIStyle fieldStyle)
        {
            if (!GUILayout.Button(_label, buttonStyle, GUILayout.Height(RowHeight))) return false;
            _action?.Invoke();
            return true;
        }
    }

    /// <summary>数値の入力欄つきのボタンの行。押すと入力欄の値を渡して呼ぶ</summary>
    internal sealed class DebugMenuIntEntry : DebugMenuEntry
    {
        private const float FieldWidth = 130f;

        private readonly string _label;
        private readonly Action<int> _action;
        private string _text;

        public DebugMenuIntEntry(
            string label,
            int defaultValue,
            Action<int> action,
            Action<DebugMenuEntry> onDispose) : base(onDispose)
        {
            _label = label;
            _action = action;
            _text = Math.Max(0, defaultValue).ToString();
        }

        public override bool Draw(GUIStyle buttonStyle, GUIStyle fieldStyle)
        {
            GUILayout.BeginHorizontal();
            _text = DigitsOnly(GUILayout.TextField(
                _text,
                9,
                fieldStyle,
                GUILayout.Width(FieldWidth),
                GUILayout.Height(RowHeight)));
            bool pressed = GUILayout.Button(_label, buttonStyle, GUILayout.Height(RowHeight));
            GUILayout.EndHorizontal();

            if (!pressed) return false;
            _action?.Invoke(int.TryParse(_text, out int value) ? value : 0);
            return true;
        }

        private string DigitsOnly(string text)
        {
            var chars = new List<char>(text.Length);
            foreach (var c in text)
            {
                if (c >= '0' && c <= '9')
                {
                    chars.Add(c);
                }
            }
            return new string(chars.ToArray());
        }
    }
}
#endif
