using System;
using UnityEngine;
using UnityEngine.UI;

namespace ToriStudio.MemoryRogue.Foundation.VisualMotion
{
    /// <summary>
    /// マップの部屋の色。枠は突破済み・現在地・未到達で変えて現在地だけ脈打ち、番号は未到達だけ薄くする。
    /// </summary>
    [Serializable]
    public sealed class RoomStateMotion
    {
        [SerializeField] private Graphic _frame;
        [SerializeField] private Color _defaultColor = new Color(0f, 0.94f, 1f, 0.3f);
        [SerializeField] private Color _currentColor = new Color(1f, 0.9f, 0f, 1f);
        [SerializeField] private Color _clearedColor = new Color(0.49f, 1f, 0.31f, 1f);
        [SerializeField] private Color _reachedNumberColor = Color.white;
        [SerializeField] private Color _unreachedNumberColor = new Color(1f, 1f, 1f, 0.45f);
        [SerializeField] private PulseSettings _pulse = new PulseSettings(PulseShape.Wave, 5f, 0.55f);

        [NonSerialized] private bool _isCurrent;

        public void SetState(Graphic number, bool isCleared, bool isCurrent)
        {
            _isCurrent = isCurrent;
            _frame.color = isCurrent ? _currentColor : (isCleared ? _clearedColor : _defaultColor);
            number.color = isCurrent || isCleared ? _reachedNumberColor : _unreachedNumberColor;
        }

        public void Apply(float time)
        {
            if (!_isCurrent) return;
            var color = _currentColor;
            color.a *= _pulse.Evaluate(time);
            _frame.color = color;
        }
    }
}
