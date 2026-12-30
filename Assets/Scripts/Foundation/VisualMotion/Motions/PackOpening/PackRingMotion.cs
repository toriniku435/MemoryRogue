using System;
using UnityEngine;
using UnityEngine.UI;

namespace ToriStudio.MemoryRogue.Foundation.VisualMotion
{
    /// <summary>
    /// 開封演出で、昇格や弾けるたびに広がる輪。輪の数だけ同時に出せ、空きがなければ出さない。
    /// 輪ごとの経過時間はこのクラスが持つ（保存はしない）。
    /// </summary>
    [Serializable]
    public sealed class PackRingMotion
    {
        [SerializeField] private RectTransform[] _rings;
        [SerializeField][Min(0.01f)] private float _duration = 0.5f;

        [NonSerialized] private float[] _ages;

        public void Reset()
        {
            EnsureAges();
            for (int i = 0; i < _ages.Length; i++)
            {
                _ages[i] = float.MaxValue;
            }
        }

        public void Spawn()
        {
            EnsureAges();
            for (int i = 0; i < _ages.Length; i++)
            {
                if (_ages[i] != float.MaxValue && _ages[i] < _duration) continue;
                _ages[i] = 0f;
                return;
            }
        }

        public void Tick(float deltaTime)
        {
            EnsureAges();
            for (int i = 0; i < _ages.Length; i++)
            {
                if (_ages[i] != float.MaxValue)
                {
                    _ages[i] += deltaTime;
                }
            }
        }

        public void Apply(Color color, int tier)
        {
            if (_rings == null) return;
            EnsureAges();
            for (int i = 0; i < _rings.Length; i++)
            {
                var ring = _rings[i];
                if (ring == null) continue;
                bool alive = _ages[i] < _duration;
                ring.gameObject.SetActive(alive);
                if (!alive) continue;
                float p = _ages[i] / _duration;
                ring.localScale = Vector3.one * Scale(p, tier);
                var image = ring.GetComponent<Graphic>();
                if (image != null)
                {
                    image.color = ColorHelper.WithAlpha(color, 1f - p);
                }
            }
        }

        public static float Scale(float progress, int tier)
        {
            return Mathf.Lerp(0.4f, 2.6f + tier * 0.6f, EasingHelper.OutQuad(progress));
        }

        private void EnsureAges()
        {
            int count = _rings != null ? _rings.Length : 0;
            if (_ages == null || _ages.Length != count)
            {
                _ages = new float[count];
                for (int i = 0; i < count; i++)
                {
                    _ages[i] = float.MaxValue;
                }
            }
        }
    }
}
