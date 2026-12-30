using System;
using UnityEngine;

namespace ToriStudio.MemoryRogue.Foundation.VisualMotion
{
    /// <summary>
    /// カーソルや印を、置かれた位置からドット単位で往復させる。揺れの形は SwingSettings、向きは _direction（右や上）。
    /// </summary>
    [Serializable]
    public sealed class SwingMotion
    {
        [SerializeField] private RectTransform _target;
        [SerializeField] private Vector2 _direction = Vector2.right;
        [SerializeField] private SwingSettings _swing = new SwingSettings();

        // 置かれた位置は、最初に動かすときに覚える
        [NonSerialized] private bool _hasOrigin;
        [NonSerialized] private Vector2 _origin;
        [NonSerialized] private float _startTime;

        public RectTransform Target => _target;

        public SwingMotion()
        {
        }

        public SwingMotion(Vector2 direction, SwingSettings swing)
        {
            _direction = direction;
            _swing = swing;
        }

        // 揺れを頭から始める。呼ばなければ time をそのまま使う
        public void Restart(float time)
        {
            _startTime = time;
        }

        public void Apply(float time)
        {
            EnsureOrigin();
            _target.anchoredPosition = _origin + _direction * _swing.Evaluate(time - _startTime);
        }

        public void SetVisible(bool isVisible)
        {
            EnsureOrigin();
            _target.gameObject.SetActive(isVisible);
            _target.anchoredPosition = _origin;
        }

        private void EnsureOrigin()
        {
            if (_hasOrigin) return;
            _origin = _target.anchoredPosition;
            _hasOrigin = true;
        }
    }
}
