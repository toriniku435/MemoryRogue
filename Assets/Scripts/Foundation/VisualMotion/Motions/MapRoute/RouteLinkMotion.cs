using System;
using UnityEngine;
using UnityEngine.UI;

namespace ToriStudio.MemoryRogue.Foundation.VisualMotion
{
    /// <summary>
    /// マップの部屋どうしを結ぶ配線の光り方。通り終えた配線だけ明るくする。どれが通り終えたかは呼び出し側が決める。
    /// </summary>
    [Serializable]
    public sealed class RouteLinkMotion
    {
        [SerializeField] private Graphic _line;
        [SerializeField] private Color _litColor = new Color(0f, 0.94f, 1f, 1f);
        [SerializeField] private Color _unlitColor = new Color(0f, 0.94f, 1f, 0.18f);

        public void SetLit(bool isLit)
        {
            _line.color = isLit ? _litColor : _unlitColor;
        }
    }
}
