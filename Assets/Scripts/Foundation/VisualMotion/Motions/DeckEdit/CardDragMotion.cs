using System;
using UnityEngine;
using UnityEngine.UI;

namespace ToriStudio.MemoryRogue.Foundation.VisualMotion
{
    /// <summary>
    /// カードを引いている間の見た目。落とせるパネルの枠を薄く光らせ、上に来たら強め、つかんだカードは少し透かす。
    /// どのパネルに落とせるか、いま上にあるかは呼び出し側が決める。光る枠は無くてもよい。
    /// </summary>
    [Serializable]
    public sealed class CardDragMotion
    {
        [SerializeField][Range(0f, 1f)] private float _idleAlpha = 0.35f;
        [SerializeField][Range(0f, 1f)] private float _hoverAlpha = 1f;
        [SerializeField][Range(0f, 1f)] private float _ghostAlpha = 0.85f;

        public void ApplyGhost(CanvasGroup ghost)
        {
            ghost.alpha = _ghostAlpha;
        }

        public void ShowTarget(Graphic highlight)
        {
            if (highlight == null) return;
            highlight.gameObject.SetActive(true);
            SetHovered(highlight, false);
        }

        public void SetHovered(Graphic highlight, bool isHovered)
        {
            if (highlight == null) return;
            highlight.color = ColorHelper.WithAlpha(highlight.color, isHovered ? _hoverAlpha : _idleAlpha);
        }

        public void HideTarget(Graphic highlight)
        {
            if (highlight == null) return;
            highlight.gameObject.SetActive(false);
        }
    }
}
