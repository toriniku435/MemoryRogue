using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace ToriStudio.MemoryRogue.Foundation.VisualMotion
{
    /// <summary>
    /// コマのゲージの色: 残っている分を点灯させ、点灯状態が変わったコマは白と本来の色を短く行き来させる（グリッチっぽく）。
    /// コマは View が作って並べ、ここには色を塗るときに渡される。
    /// </summary>
    [Serializable]
    public sealed class SegmentGaugeMotion
    {
        [SerializeField] private Color _filledColor = new Color(0f, 0.94f, 1f, 1f);
        [SerializeField] private Color _emptyColor = new Color(0f, 0.94f, 1f, 0.15f);
        [SerializeField][Min(0.01f)] private float _changeFlashDuration = 0.3f;
        [SerializeField][Min(0.01f)] private float _flickerInterval = 0.04f;

        [NonSerialized] private List<float> _flashTimes;
        [NonSerialized] private float _flickerTimer;
        [NonSerialized] private bool _flickerOn;

        public void Flash(int index)
        {
            EnsureCount(index + 1);
            _flashTimes[index] = _changeFlashDuration;
        }

        public void Tick(float deltaTime)
        {
            _flickerTimer -= deltaTime;
            if (_flickerTimer <= 0f)
            {
                _flickerTimer = _flickerInterval;
                _flickerOn = !_flickerOn;
            }
            if (_flashTimes == null) return;
            for (int i = 0; i < _flashTimes.Count; i++)
            {
                _flashTimes[i] -= deltaTime;
            }
        }

        // 最大値を超えた分のコマは塗らない
        public void Apply(IReadOnlyList<Image> segments, int value)
        {
            EnsureCount(segments.Count);
            for (int i = 0; i < segments.Count; i++)
            {
                if (!segments[i].gameObject.activeSelf) continue;
                var color = i < value ? _filledColor : _emptyColor;
                segments[i].color = _flashTimes[i] > 0f && _flickerOn ? Color.white : color;
            }
        }

        private void EnsureCount(int count)
        {
            _flashTimes ??= new List<float>();
            while (_flashTimes.Count < count)
            {
                _flashTimes.Add(0f);
            }
        }
    }
}
