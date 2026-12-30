using UnityEngine;

namespace ToriStudio.MemoryRogue.Foundation.VisualMotion
{
    /// <summary>
    /// 時間で繰り返す明滅や揺れの波形。time は秒、speed は角速度（ラジアン毎秒）。
    /// </summary>
    public static class PulseHelper
    {
        public static float Wave01(float time, float speed)
        {
            return (Mathf.Sin(time * speed) + 1f) * 0.5f;
        }

        // 0 の側で跳ね返る（呼吸するような明滅）
        public static float Bounce01(float time, float speed)
        {
            return Mathf.Abs(Mathf.Sin(time * speed));
        }

        // 0 → 1 → 0 と一度だけ膨らむ（p は 0〜1）
        public static float Swell(float p)
        {
            return Mathf.Sin(p * Mathf.PI);
        }

        public static bool Blink(float time, float rate)
        {
            return Mathf.Repeat(time * rate, 1f) < 0.5f;
        }

        public static float Cycle01(float time, float speed)
        {
            return Mathf.Repeat(time * speed, 1f);
        }
    }
}
