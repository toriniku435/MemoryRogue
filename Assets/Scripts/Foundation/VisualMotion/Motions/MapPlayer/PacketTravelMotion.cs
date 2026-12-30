using System;
using UnityEngine;

namespace ToriStudio.MemoryRogue.Foundation.VisualMotion
{
    /// <summary>
    /// 光るパケットが軌跡を残し、格子に吸着して（カクカクと）次の部屋へ飛ぶ見た目と、出発・到着の粒。
    /// 動かすのは _mover（キャラクターごと乗っている入れ物）の位置。
    /// </summary>
    [Serializable]
    public sealed class PacketTravelMotion
    {
        [SerializeField] private RectTransform _mover;
        [SerializeField] private RectTransform _packet;
        [SerializeField] private ParticleSystem _trail;
        [SerializeField] private ParticleSystem _burst;
        [SerializeField][Min(0f)] private float _step = 12f;
        // 度毎秒
        [SerializeField] private float _spinSpeed = 720f;

        public void PlaceAt(Vector2 position)
        {
            _mover.anchoredPosition = position;
            _packet.gameObject.SetActive(false);
        }

        public void Burst()
        {
            if (_burst != null)
            {
                _burst.Play();
            }
        }

        public void ApplyTravel(Vector2 from, Vector2 to, float progress, float time)
        {
            _mover.anchoredPosition = progress < 1f
                ? PixelSnapHelper.SnapToward(
                    Vector2.LerpUnclamped(from, to, EasingHelper.SmoothStep(progress)),
                    to,
                    _step)
                : to;
            _packet.gameObject.SetActive(true);
            _packet.localRotation = Quaternion.Euler(0f, 0f, time * _spinSpeed);
            if (_trail != null && !_trail.isEmitting)
            {
                _trail.Play();
            }
        }

        public void Land()
        {
            _packet.gameObject.SetActive(false);
            if (_trail != null)
            {
                _trail.Stop(true, ParticleSystemStopBehavior.StopEmitting);
            }
            Burst();
        }
    }
}
