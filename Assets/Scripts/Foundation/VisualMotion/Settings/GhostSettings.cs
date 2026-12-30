using System;
using UnityEngine;

namespace ToriStudio.MemoryRogue.Foundation.VisualMotion
{
    /// <summary>
    /// 色ずれの残像（シアン/マゼンタのコピー）をずらす調整値。
    /// 残像の番号の偶奇で左右に分け、呼ぶたびにずれ幅を minRate〜maxRate 倍にばらつかせる。
    /// </summary>
    [Serializable]
    public sealed class GhostSettings
    {
        [SerializeField] private Vector2 _offset = new Vector2(8f, 0f);
        [SerializeField][Min(0f)] private float _minRate = 0.5f;
        [SerializeField][Min(0f)] private float _maxRate = 1.5f;

        public GhostSettings()
        {
        }

        public GhostSettings(Vector2 offset, float minRate, float maxRate)
        {
            _offset = offset;
            _minRate = minRate;
            _maxRate = maxRate;
        }

        public Vector2 Evaluate(int index, MotionRandom random = null)
        {
            return GlitchHelper.GhostOffset(index, _offset, _minRate, _maxRate, random);
        }
    }
}
