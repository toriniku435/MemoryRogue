using System;
using UnityEngine;

namespace ToriStudio.MemoryRogue.Foundation.VisualMotion
{
    /// <summary>
    /// グリッチで画面に走るノイズの帯を、呼ぶたびに散らす調整値。
    /// 位置と大きさの範囲は、View が渡す倍率（領域の大きさ、または 1）を掛けて使う。
    /// どの軸を領域に合わせるかは View ごとに違うので、倍率で受け取る。
    /// </summary>
    [Serializable]
    public sealed class NoiseBarSettings
    {
        [SerializeField][Range(0f, 1f)] private float _showChance = 0.6f;
        [SerializeField] private Vector2 _xRange = new Vector2(-0.5f, 0.5f);
        [SerializeField] private Vector2 _yRange = new Vector2(-0.5f, 0.5f);
        [SerializeField] private Vector2 _widthRange = new Vector2(80f, 480f);
        [SerializeField] private Vector2 _heightRange = new Vector2(3f, 10f);
        [SerializeField] private Vector2 _alphaRange = new Vector2(0.5f, 0.9f);

        public NoiseBarSettings()
        {
        }

        public NoiseBarSettings(
            float showChance,
            Vector2 xRange,
            Vector2 yRange,
            Vector2 widthRange,
            Vector2 heightRange)
        {
            _showChance = showChance;
            _xRange = xRange;
            _yRange = yRange;
            _widthRange = widthRange;
            _heightRange = heightRange;
        }

        // false なら、この帯は今回は隠す
        public bool TryScatter(
            Vector2 positionScale,
            Vector2 sizeScale,
            Color[] colors,
            out NoiseBar bar,
            MotionRandom random = null)
        {
            var r = random ?? MotionRandom.Shared;
            bar = default;
            if (!r.Chance(_showChance)) return false;

            var color = colors != null && colors.Length > 0 ? colors[r.Range(0, colors.Length)] : Color.white;
            color.a = r.Range(_alphaRange.x, _alphaRange.y);
            bar = new NoiseBar(
                new Vector2(
                    r.Range(_xRange.x, _xRange.y) * positionScale.x,
                    r.Range(_yRange.x, _yRange.y) * positionScale.y),
                new Vector2(
                    r.Range(_widthRange.x, _widthRange.y) * sizeScale.x,
                    r.Range(_heightRange.x, _heightRange.y) * sizeScale.y),
                color);
            return true;
        }
    }

    /// <summary>
    /// NoiseBarSettings が散らした帯1本の位置・大きさ・色。
    /// </summary>
    public readonly struct NoiseBar
    {
        public Vector2 Position { get; }
        public Vector2 Size { get; }
        public Color Color { get; }

        public NoiseBar(Vector2 position, Vector2 size, Color color)
        {
            Position = position;
            Size = size;
            Color = color;
        }
    }
}
