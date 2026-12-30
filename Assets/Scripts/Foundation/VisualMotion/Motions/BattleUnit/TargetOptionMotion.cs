using System;
using UnityEngine;
using UnityEngine.UI;

namespace ToriStudio.MemoryRogue.Foundation.VisualMotion
{
    /// <summary>
    /// 対象の候補一覧の1件を指したときの見た目。枠の色を変えて、全体を少し大きくする。
    /// </summary>
    [Serializable]
    public sealed class TargetOptionMotion
    {
        // クリック判定もこれで受けるので、消さずに色だけ変える
        [SerializeField] private Graphic _frame;
        [SerializeField] private Color _normalColor = new Color(0f, 0.94f, 1f, 1f);
        [SerializeField] private Color _hoverColor = new Color(1f, 0.9f, 0f, 1f);
        [SerializeField] private float _hoverScale = 1.1f;

        public void SetHovered(Transform body, bool isHovered)
        {
            _frame.color = isHovered ? _hoverColor : _normalColor;
            body.localScale = Vector3.one * (isHovered ? _hoverScale : 1f);
        }
    }
}
