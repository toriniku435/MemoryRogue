using System;
using UnityEngine;
using UnityEngine.UI;

namespace ToriStudio.MemoryRogue.Foundation.VisualMotion
{
    /// <summary>
    /// 対象として選べるユニットの光り方。選べる間と指されている間だけ色を変えて脈打つ（指されているほうが優先）。
    /// </summary>
    [Serializable]
    public sealed class TargetHighlightMotion
    {
        // クリック判定にも使うので、透明にする場合も Graphic 自体は消さないこと（消すとレイキャストに当たらなくなる）
        [SerializeField] private Graphic _graphic;
        [SerializeField] private Color _normalColor = new Color(1f, 1f, 1f, 0.15f);
        [SerializeField] private Color _selectableColor = new Color(1f, 0.35f, 0.35f, 0.6f);
        [SerializeField] private PulseSettings _selectablePulse = new PulseSettings(PulseShape.Wave, 4f, 0.45f);
        [SerializeField] private Color _focusedColor = new Color(1f, 0.9f, 0f, 1f);
        [SerializeField] private PulseSettings _focusedPulse = new PulseSettings(PulseShape.Wave, 10f, 0.75f);

        [NonSerialized] private bool _isSelectable;
        [NonSerialized] private bool _isFocused;

        private Color CurrentColor => _isFocused ? _focusedColor : _isSelectable ? _selectableColor : _normalColor;

        public void SetSelectable(bool isSelectable)
        {
            _isSelectable = isSelectable;
            _graphic.color = CurrentColor;
        }

        public void SetFocused(bool isFocused)
        {
            _isFocused = isFocused;
            _graphic.color = CurrentColor;
        }

        public void Apply(float time)
        {
            if (!_isSelectable && !_isFocused) return;
            var color = CurrentColor;
            color.a *= (_isFocused ? _focusedPulse : _selectablePulse).Evaluate(time);
            _graphic.color = color;
        }
    }
}
