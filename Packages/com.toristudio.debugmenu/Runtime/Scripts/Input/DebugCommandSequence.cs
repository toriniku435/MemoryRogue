#if UNITY_EDITOR || DEVELOPMENT_BUILD
using System.Collections.Generic;
using System.Text;

namespace ToriStudio.DebugMenu
{
    /// <summary>
    /// 1文字ずつ受け取り、隠しコマンドの並びが揃ったかを判定する。揃ったら入力を空にする（"070707" で二度反応しないように）。
    /// maxDuration を渡すと、その秒数に収まったときだけ揃ったとみなす（遊んでいる最中のタップで偶然揃わないように）。
    /// </summary>
    internal sealed class DebugCommandSequence
    {
        private readonly string _sequence;
        private readonly float _maxDuration;
        private readonly StringBuilder _recent = new StringBuilder();
        private readonly List<float> _times = new List<float>();

        public DebugCommandSequence(string sequence, float maxDuration = float.PositiveInfinity)
        {
            _sequence = sequence ?? string.Empty;
            _maxDuration = maxDuration;
        }

        // 1文字入力する。これで並びが揃ったら true（時間の制限は見ない）
        public bool Input(char c)
        {
            return Input(c, 0f);
        }

        // 1文字を、入力した時刻（秒）とともに入力する。これで並びが制限時間内に揃ったら true
        public bool Input(char c, float time)
        {
            if (_sequence.Length == 0) return false;

            _recent.Append(c);
            _times.Add(time);
            if (_recent.Length > _sequence.Length)
            {
                int overflow = _recent.Length - _sequence.Length;
                _recent.Remove(0, overflow);
                _times.RemoveRange(0, overflow);
            }

            if (_recent.ToString() != _sequence) return false;
            if (time - _times[0] > _maxDuration) return false;

            _recent.Clear();
            _times.Clear();
            return true;
        }
    }
}
#endif
