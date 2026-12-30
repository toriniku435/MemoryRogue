using System;
using UnityEngine;

namespace ToriStudio.MemoryRogue.Foundation.VisualMotion
{
    /// <summary>
    /// マップの経路（配線・部屋・プレイヤーの3つの親）をそろって横へずらし、ページ送りでは格子に吸着しながら流す。
    /// </summary>
    [Serializable]
    public sealed class RouteScrollMotion
    {
        // 部屋の位置からプレイヤーの位置を出せるよう、3つの親は位置もアンカーも同じにしてある
        [SerializeField] private RectTransform[] _layers = new RectTransform[0];
        [SerializeField][Min(0f)] private float _step = 12f;

        // シーンに置いたままの位置（ずらす前の基準）
        [NonSerialized] private Vector2[] _basePositions;
        [NonSerialized] private float _from;
        [NonSerialized] private float _to;
        [NonSerialized] private float _duration;
        [NonSerialized] private float _time;
        [NonSerialized] private bool _isPlaying;

        public bool IsPlaying => _isPlaying;

        // 経路の座標の x = offset が、画面の真ん中に来るようにする
        public void SetOffset(float offset)
        {
            _isPlaying = false;
            Apply(offset);
        }

        public void Play(float from, float to, float duration)
        {
            _from = from;
            _to = to;
            _duration = Mathf.Max(0.01f, duration);
            _time = 0f;
            _isPlaying = true;
            Apply(from);
        }

        // 流し終えた回だけ true
        public bool Tick(float deltaTime)
        {
            if (!_isPlaying) return false;

            _time += deltaTime;
            float p = Mathf.Clamp01(_time / _duration);
            Apply(PixelSnapHelper.SteppedLerp(_from, _to, EasingHelper.SmoothStep(p), _step));
            _isPlaying = p < 1f;
            return !_isPlaying;
        }

        private void Apply(float offset)
        {
            CaptureBasePositions();
            for (int i = 0; i < _layers.Length; i++)
            {
                if (_layers[i] != null)
                {
                    _layers[i].anchoredPosition = _basePositions[i] - new Vector2(offset, 0f);
                }
            }
        }

        private void CaptureBasePositions()
        {
            if (_basePositions != null) return;
            _basePositions = new Vector2[_layers.Length];
            for (int i = 0; i < _layers.Length; i++)
            {
                _basePositions[i] = _layers[i] != null ? _layers[i].anchoredPosition : Vector2.zero;
            }
        }
    }
}
