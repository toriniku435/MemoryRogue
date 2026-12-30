using System;
using UnityEngine;
using UnityEngine.UI;

namespace ToriStudio.MemoryRogue.Foundation.VisualMotion
{
    /// <summary>
    /// 開封演出で、パックとソケットの光を脈打たせる。段が上がるほど速く、強く脈打つ。
    /// Evaluate は計算だけ（部品に触らない）、Apply はそれを部品に当てる。
    /// </summary>
    [Serializable]
    public sealed class PackGlowMotion
    {
        [SerializeField] private Image _glow;
        [SerializeField] private Image _socketGlow;
        [SerializeField] private Image _packCore;
        [SerializeField][Min(0f)] private float _baseSpeed = 4f;
        [SerializeField][Min(0f)] private float _speedPerTier = 5f;

        public PackGlowFrame Evaluate(int tier, PackGlowStage stage, float time)
        {
            float pulse = 0.1f + 0.9f * PulseHelper.Wave01(time, _baseSpeed + tier * _speedPerTier);
            float strength = stage == PackGlowStage.Insert ? 0.3f : 0.55f + tier * 0.2f;
            float releaseBoost = stage == PackGlowStage.Release ? 0.5f : 0f;
            return new PackGlowFrame(
                Mathf.Clamp01(strength * pulse + releaseBoost),
                1f + tier * 0.25f + pulse * 0.1f,
                0.35f + 0.3f * pulse,
                0.6f + 0.4f * pulse);
        }

        public void Apply(Color color, int tier, PackGlowStage stage, float time)
        {
            var frame = Evaluate(tier, stage, time);
            if (_glow != null)
            {
                _glow.color = ColorHelper.WithAlpha(color, frame.GlowAlpha);
                _glow.rectTransform.localScale = Vector3.one * frame.GlowScale;
            }
            if (_socketGlow != null)
            {
                _socketGlow.color = ColorHelper.WithAlpha(color, frame.SocketAlpha);
            }
            if (_packCore != null)
            {
                _packCore.color = ColorHelper.WithAlpha(color, frame.CoreAlpha);
            }
        }
    }

    /// <summary>
    /// PackGlowMotion が1フレーム分に計算した、光の濃さと大きさ。
    /// </summary>
    public readonly struct PackGlowFrame
    {
        public float GlowAlpha { get; }
        public float GlowScale { get; }
        public float SocketAlpha { get; }
        public float CoreAlpha { get; }

        public PackGlowFrame(float glowAlpha, float glowScale, float socketAlpha, float coreAlpha)
        {
            GlowAlpha = glowAlpha;
            GlowScale = glowScale;
            SocketAlpha = socketAlpha;
            CoreAlpha = coreAlpha;
        }
    }
}
