using System;
using UnityEngine;

namespace ToriStudio.MemoryRogue.Foundation.VisualMotion
{
    /// <summary>
    /// 数秒おきに一瞬だけグリッチを起こす時計。ずっと揺れていると読みにくいので、たまに起きるだけにする。
    /// グリッチ中は _tickInterval ごとに Tick を返す（毎フレーム振り直すと細かすぎて灰色に見える）。
    /// </summary>
    [Serializable]
    public sealed class IntermittentGlitchTimer
    {
        [SerializeField] private Vector2 _intervalRange = new Vector2(2.5f, 4.5f);
        [SerializeField][Min(0.01f)] private float _duration = 0.22f;
        [SerializeField][Min(0.01f)] private float _tickInterval = 0.04f;

        [NonSerialized] private float _untilNext;
        [NonSerialized] private float _left;
        [NonSerialized] private float _tickTimer;

        public IntermittentGlitchTimer()
        {
        }

        public IntermittentGlitchTimer(Vector2 intervalRange, float duration, float tickInterval)
        {
            _intervalRange = intervalRange;
            _duration = duration;
            _tickInterval = tickInterval;
        }

        public void Restart(MotionRandom random = null)
        {
            _left = 0f;
            _untilNext = (random ?? MotionRandom.Shared).Range(_intervalRange.x, _intervalRange.y);
        }

        public GlitchTimerEvent Tick(float deltaTime, MotionRandom random = null)
        {
            if (_left > 0f)
            {
                _left -= deltaTime;
                _tickTimer -= deltaTime;
                if (_left <= 0f)
                {
                    Restart(random);
                    return GlitchTimerEvent.End;
                }
                if (_tickTimer > 0f) return GlitchTimerEvent.None;
                _tickTimer = _tickInterval;
                return GlitchTimerEvent.Tick;
            }

            _untilNext -= deltaTime;
            if (_untilNext <= 0f)
            {
                _left = _duration;
                _tickTimer = 0f;
            }
            return GlitchTimerEvent.None;
        }
    }

    /// <summary>
    /// グリッチの時計が知らせること（見た目を振り直す番 / 終わって元に戻す）。
    /// </summary>
    public enum GlitchTimerEvent
    {
        None,
        Tick,
        End,
    }
}
