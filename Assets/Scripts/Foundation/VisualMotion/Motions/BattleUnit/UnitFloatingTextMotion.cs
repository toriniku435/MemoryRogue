using System;
using UnityEngine;

namespace ToriStudio.MemoryRogue.Foundation.VisualMotion
{
    /// <summary>
    /// ユニットの上に浮かせる文字（HP の増減の数字、状態効果の名前）を、どこにどの色で出すか。
    /// 状態効果はダメージと同時に付くことが多いので数字より下から出し、続けて出た分は1段ずつ下へずらす。
    /// </summary>
    [Serializable]
    public sealed class UnitFloatingTextMotion
    {
        [SerializeField] private Vector2 _numberOffset = new Vector2(0f, 60f);
        [SerializeField] private Color _damageColor = new Color(1f, 0.25f, 0.5f, 1f);
        [SerializeField] private Color _healColor = new Color(0.2f, 0.75f, 0.6f, 1f);
        [SerializeField] private Vector2 _statusOffset = new Vector2(0f, -70f);
        [SerializeField] private Color _statusColor = new Color(1f, 0.9f, 0.3f);
        [SerializeField] private Color _blockedStatusColor = new Color(0.7f, 0.72f, 0.8f);
        // この秒数以内に続けて出た状態効果は、前の段の下へ
        [SerializeField][Min(0f)] private float _statusStackWindow = 0.4f;
        [SerializeField] private float _statusRowHeight = 38f;
        [SerializeField] private Vector2 _jitter = new Vector2(30f, 10f);

        [NonSerialized] private float _lastStatusTime = -1f;
        [NonSerialized] private int _statusRow;

        public static string FormatHpDelta(int delta)
        {
            return delta < 0 ? delta.ToString() : $"+{delta}";
        }

        public Color HpColor(int delta)
        {
            return delta < 0 ? _damageColor : _healColor;
        }

        public Color StatusColor(bool isBlocked)
        {
            return isBlocked ? _blockedStatusColor : _statusColor;
        }

        public Vector2 NextNumberPosition(MotionRandom random = null)
        {
            return _numberOffset + Jitter(random);
        }

        public Vector2 NextStatusPosition(float now, MotionRandom random = null)
        {
            _statusRow = _lastStatusTime >= 0f && now - _lastStatusTime < _statusStackWindow ? _statusRow + 1 : 0;
            _lastStatusTime = now;
            return _numberOffset + _statusOffset + Vector2.down * (_statusRowHeight * _statusRow) + Jitter(random);
        }

        private Vector2 Jitter(MotionRandom random)
        {
            return new Vector2(GlitchHelper.Jitter(_jitter.x, random), GlitchHelper.Jitter(_jitter.y, random));
        }
    }
}
