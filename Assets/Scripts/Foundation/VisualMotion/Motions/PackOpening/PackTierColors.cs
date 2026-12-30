using System;
using UnityEngine;

namespace ToriStudio.MemoryRogue.Foundation.VisualMotion
{
    /// <summary>
    /// 開封演出の光の色の揺らぎ。段（0 ノーマル, 1 レア, 2 エピック）の色を受け取り、
    /// エピックだけはその色を基調に虹色へ揺らす。段ごとの色は呼ぶ側が持つ。
    /// </summary>
    [Serializable]
    public sealed class PackTierColors
    {
        private const int RainbowTier = 2;

        [SerializeField][Min(0f)] private float _rainbowSpeed = 0.6f;
        [SerializeField][Range(0f, 1f)] private float _rainbowBlend = 0.35f;

        public Color Evaluate(Color baseColor, int tier, float time)
        {
            if (tier < RainbowTier) return baseColor;
            float hue = PulseHelper.Cycle01(time, _rainbowSpeed);
            return Color.Lerp(baseColor, Color.HSVToRGB(hue, 0.7f, 1f), _rainbowBlend);
        }
    }
}
