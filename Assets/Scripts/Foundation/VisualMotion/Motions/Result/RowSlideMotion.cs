using System;
using System.Collections.Generic;
using UnityEngine;

namespace ToriStudio.MemoryRogue.Foundation.VisualMotion
{
    /// <summary>
    /// 行を左からすべり込ませながら現す。行ごとの経過時間は View が渡し、_duration で定位置（Inspector で置いた位置）に着く。
    /// 定位置は、その行を最初に動かす前の位置を覚えておく。
    /// </summary>
    [Serializable]
    public sealed class RowSlideMotion
    {
        [SerializeField] private float _slide = 40f;
        [SerializeField][Min(0.01f)] private float _duration = 0.15f;

        [NonSerialized] private Dictionary<RectTransform, Vector2> _bases;

        // 着き終える時間。ここまで飛ばせば、動かずに出そろう
        public float Duration => _duration;

        public void Apply(CanvasGroup row, float elapsed)
        {
            float p = Mathf.Clamp01(elapsed / _duration);
            row.alpha = p;

            _bases ??= new Dictionary<RectTransform, Vector2>();
            var rt = (RectTransform)row.transform;
            if (!_bases.TryGetValue(rt, out var basePosition))
            {
                basePosition = rt.anchoredPosition;
                _bases[rt] = basePosition;
            }
            rt.anchoredPosition = basePosition + Vector2.left * ((1f - p) * (1f - p) * _slide);
        }
    }
}
