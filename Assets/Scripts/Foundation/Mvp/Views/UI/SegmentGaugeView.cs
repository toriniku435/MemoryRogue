using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using ToriStudio.Framework2D.VContainer;
using ToriStudio.MemoryRogue.Foundation.VisualMotion;

namespace ToriStudio.MemoryRogue.Foundation.Views
{
    /// <summary>
    /// 最大値ぶんのコマを横に並べ、残っている分だけ点灯させるゲージ。色と明滅は SegmentGaugeMotion。
    /// コマはスクリプトで並べ、並べ切れないときは _segmentParent の幅に収まるまでコマと間隔を同じ割合で細くする。
    /// </summary>
    public sealed class SegmentGaugeView : ManagedComponentBase
    {
        [SerializeField] private RectTransform _segmentParent;
        [SerializeField] private Image _segmentPrefab;
        [SerializeField] private float _segmentWidth = 40f;
        [SerializeField] private float _spacing = 6f;
        [SerializeField] private SegmentGaugeMotion _motion = new SegmentGaugeMotion();

        private readonly List<Image> _segments = new List<Image>();
        private int _value = -1;

        protected override void OnInitialize()
        {
        }

        protected override void OnUpdate()
        {
            if (_value < 0) return;
            _motion.Tick(MotionTimeHelper.Cap(Time.unscaledDeltaTime));
            _motion.Apply(_segments, _value);
        }

        public void SetValue(int value, int max)
        {
            max = Mathf.Max(0, max);
            value = Mathf.Clamp(value, 0, max);

            while (_segments.Count < max)
            {
                _segments.Add(Instantiate(_segmentPrefab, _segmentParent));
            }

            float segmentWidth = _segmentWidth;
            float spacing = _spacing;
            float total = max * segmentWidth + Mathf.Max(0, max - 1) * spacing;
            float available = _segmentParent.rect.width;
            if (available > 0f && total > available)
            {
                float shrink = available / total;
                segmentWidth *= shrink;
                spacing *= shrink;
                total = available;
            }

            for (int i = 0; i < _segments.Count; i++)
            {
                bool active = i < max;
                _segments[i].gameObject.SetActive(active);
                if (!active) continue;

                var rect = _segments[i].rectTransform;
                rect.sizeDelta = new Vector2(segmentWidth, rect.sizeDelta.y);
                rect.anchoredPosition = new Vector2(-total / 2f + segmentWidth / 2f + i * (segmentWidth + spacing), 0f);

                // 初回表示では明滅させない。以降は点灯状態が変わったコマだけ
                bool wasFilled = i < _value;
                bool isFilled = i < value;
                if (_value >= 0 && wasFilled != isFilled)
                {
                    _motion.Flash(i);
                }
            }

            _value = value;
            _motion.Apply(_segments, _value);
        }
    }
}
