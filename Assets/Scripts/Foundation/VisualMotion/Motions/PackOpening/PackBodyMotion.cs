using System;
using UnityEngine;
using UnityEngine.UI;

namespace ToriStudio.MemoryRogue.Foundation.VisualMotion
{
    /// <summary>
    /// 開封演出のパック本体：上からカクカクと差し込まれ、読み込み中は震え、最後は光になって弾ける。
    /// </summary>
    [Serializable]
    public sealed class PackBodyMotion
    {
        [SerializeField] private RectTransform _pack;
        [SerializeField][Min(1f)] private float _insertDistance = 300f;
        [SerializeField][Min(1f)] private float _step = 12f;
        [SerializeField][Min(0f)] private float _chargeTremble = 0.5f;
        [SerializeField][Min(0f)] private float _chargeTremblePerTier = 1.5f;
        [SerializeField][Min(0f)] private float _overflowTremble = 6f;
        [SerializeField][Min(1f)] private float _releaseScale = 1.8f;

        public void Show()
        {
            _pack.gameObject.SetActive(true);
            _pack.localScale = Vector3.one;
            SetAlpha(1f);
        }

        public void Hide()
        {
            _pack.gameObject.SetActive(false);
        }

        public void ApplyInsert(float progress)
        {
            float y = PixelSnapHelper.Snap(Mathf.Lerp(_insertDistance, 0f, EasingHelper.InQuad(progress)), _step);
            _pack.anchoredPosition = new Vector2(0f, y);
        }

        public void ApplyCharge(int tier)
        {
            _pack.anchoredPosition = GlitchHelper.Tremble(_chargeTremble + tier * _chargeTremblePerTier);
        }

        public void ApplyOverflow()
        {
            _pack.anchoredPosition = GlitchHelper.Tremble(_overflowTremble);
        }

        public void ApplyRelease(float progress)
        {
            _pack.localScale = Vector3.one * Mathf.Lerp(1f, _releaseScale, progress);
            SetAlpha(1f - progress);
        }

        private void SetAlpha(float alpha)
        {
            foreach (var graphic in _pack.GetComponentsInChildren<Graphic>())
            {
                graphic.color = ColorHelper.WithAlpha(graphic.color, alpha);
            }
        }
    }
}
