using UnityEngine;

namespace ToriStudio.MemoryRogue.Foundation.VisualMotion
{
    /// <summary>
    /// グリッチ（横ぶれ・震え・明滅・色ずれの残像）の値。乱数は渡された MotionRandom から引く
    /// （省略すると MotionRandom.Shared）。どれも毎回違う値を返すので、呼ぶ間隔が見た目の速さになる。
    /// </summary>
    public static class GlitchHelper
    {
        // chance の確率で dimAlpha、それ以外は 1
        public static float Flicker(float chance, float dimAlpha, MotionRandom random = null)
        {
            return Resolve(random).Chance(chance) ? dimAlpha : 1f;
        }

        public static float Jitter(float amount, MotionRandom random = null)
        {
            return Resolve(random).Range(-amount, amount);
        }

        public static Vector2 Tremble(float amount, MotionRandom random = null)
        {
            var r = Resolve(random);
            return new Vector2(r.Range(-amount, amount), r.Range(-amount, amount));
        }

        public static Vector2 Shake(float amount, MotionRandom random = null)
        {
            return Resolve(random).InsideUnitCircle() * amount;
        }

        // index の偶奇で左右に分け、ずれ幅を毎回ばらつかせる
        public static float GhostOffset(
            int index,
            float offset,
            float minRate,
            float maxRate,
            MotionRandom random = null)
        {
            float side = index % 2 == 0 ? -1f : 1f;
            return side * offset * Resolve(random).Range(minRate, maxRate);
        }

        public static Vector2 GhostOffset(
            int index,
            Vector2 offset,
            float minRate,
            float maxRate,
            MotionRandom random = null)
        {
            float side = index % 2 == 0 ? -1f : 1f;
            return side * offset * Resolve(random).Range(minRate, maxRate);
        }

        // 乱数ではないので、同じ step の間は同じずれを保つ
        public static float StepNoise(int step)
        {
            return Mathf.Sin(step * 12.9898f) * 43758.5453f % 1f;
        }

        private static MotionRandom Resolve(MotionRandom random)
        {
            return random ?? MotionRandom.Shared;
        }
    }
}
