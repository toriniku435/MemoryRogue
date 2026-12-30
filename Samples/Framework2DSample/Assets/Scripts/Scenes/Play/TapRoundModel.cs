using System;

namespace Framework2DSample
{
    /// <summary>
    /// 1回分のルール: 時間内に押した数を数える。Unity の時計も画面も知らない
    /// </summary>
    public sealed class TapRoundModel
    {
        public int Count { get; private set; }

        public float RemainingSeconds { get; private set; }

        public bool IsFinished => RemainingSeconds <= 0f;

        public TapRoundModel(float seconds)
        {
            RemainingSeconds = seconds;
        }

        public void Tap()
        {
            if (IsFinished) return;
            Count++;
        }

        public void Advance(float deltaSeconds)
        {
            RemainingSeconds = Math.Max(0f, RemainingSeconds - deltaSeconds);
        }
    }
}
