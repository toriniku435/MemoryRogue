using System;
using UnityEngine;

namespace ToriStudio.MemoryRogue.Foundation.VisualMotion
{
    /// <summary>
    /// トークンの数え上げ: 数字は最初速く最後ゆっくり上がり（いくつになったか読めるように）、上がりきったらアイコンが弾む。
    /// 表示する値と終わりの通知は View が持ち、ここは途中の値と弾みだけを決める。
    /// </summary>
    [Serializable]
    public sealed class TokenCounterMotion
    {
        // 未設定でもよい
        [SerializeField] private RectTransform _pulseTarget;
        [SerializeField][Min(0.01f)] private float _countDuration = 0.6f;
        [SerializeField][Min(0.01f)] private float _pulseDuration = 0.25f;
        [SerializeField][Min(1f)] private float _pulseScale = 1.35f;

        [NonSerialized] private int _from;
        [NonSerialized] private int _to;
        [NonSerialized] private float _time;
        [NonSerialized] private float _pulseTime = -1f;

        public void BeginCount(int from, int to)
        {
            _from = from;
            _to = to;
            _time = 0f;
        }

        public int AdvanceCount(float deltaTime, out bool isDone)
        {
            _time += deltaTime;
            float t = Mathf.Clamp01(_time / _countDuration);
            isDone = t >= 1f;
            return Mathf.RoundToInt(Mathf.Lerp(_from, _to, EasingHelper.OutQuad(t)));
        }

        public void Pulse()
        {
            _pulseTime = 0f;
        }

        public void TickPulse(float deltaTime)
        {
            if (_pulseTime < 0f || _pulseTarget == null) return;
            _pulseTime += deltaTime;
            float p = Mathf.Clamp01(_pulseTime / _pulseDuration);
            float scale = Mathf.Lerp(_pulseScale, 1f, EasingHelper.OutQuad(p));
            _pulseTarget.localScale = new Vector3(scale, scale, 1f);
            if (p >= 1f)
            {
                _pulseTime = -1f;
            }
        }
    }
}
