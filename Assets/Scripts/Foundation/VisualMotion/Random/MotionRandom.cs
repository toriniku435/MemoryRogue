using UnityEngine;

namespace ToriStudio.MemoryRogue.Foundation.VisualMotion
{
    /// <summary>
    /// 演出用の乱数。Helper が UnityEngine.Random の共有状態に触れないよう、ここから引く。
    /// ふだんは Shared を使い、テストは種を決めたものを渡して結果を固定する。
    /// </summary>
    public sealed class MotionRandom
    {
        private readonly System.Random _random;

        public static MotionRandom Shared { get; } = new MotionRandom();

        public float Value => (float)_random.NextDouble();

        public MotionRandom()
        {
            _random = new System.Random();
        }

        public MotionRandom(int seed)
        {
            _random = new System.Random(seed);
        }

        public float Range(float min, float max)
        {
            return min + (max - min) * Value;
        }

        // max は含まない
        public int Range(int min, int max)
        {
            if (max <= min) return min;
            return _random.Next(min, max);
        }

        public bool Chance(float probability)
        {
            return Value < probability;
        }

        public Vector2 InsideUnitCircle()
        {
            float angle = Range(0f, Mathf.PI * 2f);
            float radius = Mathf.Sqrt(Value);
            return new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * radius;
        }
    }
}
