using System;
using UnityEngine;

namespace ToriStudio.MemoryRogue.Foundation.VisualMotion
{
    /// <summary>
    /// マップのプレイヤーが次の部屋へ進む動きの全体: 少し待つ → 分解 → パケットの転送 → 再構成。
    /// 段階ごとの見た目は BodyWarpMotion / PacketTravelMotion が持ち、ここは順番と長さだけを決める。
    /// </summary>
    [Serializable]
    public sealed class PlayerTravelMotion
    {
        /// <summary>移動の動きの段階。</summary>
        private enum Phase { Idle, Wait, Dissolve, Travel, Assemble }

        [SerializeField] private BodyWarpMotion _bodyWarp;
        [SerializeField] private PacketTravelMotion _packet;

        // 何が起きるか目で追えるように、画面が見えてから少し待って動き出す
        [SerializeField][Min(0f)] private float _startDelay = 0.25f;
        [SerializeField][Min(0.01f)] private float _dissolveDuration = 0.35f;
        [SerializeField][Min(0.01f)] private float _travelDuration = 0.7f;
        [SerializeField][Min(0.01f)] private float _assembleDuration = 0.35f;

        [NonSerialized] private Phase _phase;
        [NonSerialized] private float _time;
        [NonSerialized] private Vector2 _from;
        [NonSerialized] private Vector2 _to;

        // ページ送りをこれに合わせる
        public float TravelDuration => _travelDuration;

        public void PlaceAt(Vector2 position)
        {
            _phase = Phase.Idle;
            _packet.PlaceAt(position);
            _bodyWarp.Show();
        }

        public void Play(Vector2 from, Vector2 to)
        {
            PlaceAt(from);
            _from = from;
            _to = to;
            Next(Phase.Wait);
        }

        public PlayerTravelEvent Tick(float deltaTime)
        {
            if (_phase == Phase.Idle) return PlayerTravelEvent.None;

            _time += deltaTime;
            switch (_phase)
            {
                case Phase.Wait:
                    ApplyWait();
                    return PlayerTravelEvent.None;
                case Phase.Dissolve: return ApplyDissolve();
                case Phase.Travel: return ApplyTravel();
                default:
                    ApplyAssemble();
                    return PlayerTravelEvent.None;
            }
        }

        private void ApplyWait()
        {
            if (_time < _startDelay) return;
            _packet.Burst();
            Next(Phase.Dissolve);
        }

        private PlayerTravelEvent ApplyDissolve()
        {
            float p = Mathf.Clamp01(_time / _dissolveDuration);
            _bodyWarp.ApplyDissolve(p);
            if (p < 1f) return PlayerTravelEvent.None;
            Next(Phase.Travel);
            return PlayerTravelEvent.Departed;
        }

        private PlayerTravelEvent ApplyTravel()
        {
            float p = Mathf.Clamp01(_time / _travelDuration);
            _packet.ApplyTravel(_from, _to, p, _time);
            if (p < 1f) return PlayerTravelEvent.None;
            _packet.Land();
            Next(Phase.Assemble);
            return PlayerTravelEvent.Arrived;
        }

        private void ApplyAssemble()
        {
            float p = Mathf.Clamp01(_time / _assembleDuration);
            _bodyWarp.ApplyAssemble(p);
            if (p < 1f) return;
            _bodyWarp.Show();
            _phase = Phase.Idle;
        }

        private void Next(Phase phase)
        {
            _phase = phase;
            _time = 0f;
        }
    }
}
