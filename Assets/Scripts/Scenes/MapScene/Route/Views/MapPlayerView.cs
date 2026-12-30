using System;
using UnityEngine;
using UnityEngine.UI;
using ToriStudio.Framework2D.VContainer;
using ToriStudio.MemoryRogue.Foundation.VisualMotion;

namespace ToriStudio.MemoryRogue.MapScene.Route
{
    /// <summary>
    /// マップ上のプレイヤー。立ち位置と次の部屋へ進む動きは PlayerTravelMotion に任せ、飛び始めと到着を呼んだ側へ知らせる。
    /// どこへ進むかは Presenter が決める。
    /// </summary>
    public sealed class MapPlayerView : ManagedComponentBase
    {
        [SerializeField] private PlayerTravelMotion _motion = new PlayerTravelMotion();
        [SerializeField] private Image _portrait;

        private Action _onArrived;
        private Action _onDeparted;

        // ページ送りのスクロールをこれに合わせる
        public float TravelDuration => _motion.TravelDuration;

        protected override void OnInitialize()
        {
        }

        protected override void OnUpdate()
        {
            switch (_motion.Tick(MotionTimeHelper.Cap(Time.unscaledDeltaTime)))
            {
                case PlayerTravelEvent.Departed:
                    var departed = _onDeparted;
                    _onDeparted = null;
                    departed?.Invoke();
                    break;
                case PlayerTravelEvent.Arrived:
                    var arrived = _onArrived;
                    _onArrived = null;
                    arrived?.Invoke();
                    break;
            }
        }

        // null のときはシーンに置いてある絵をそのまま使う
        public void SetPortrait(Sprite portrait)
        {
            if (_portrait == null || portrait == null) return;
            _portrait.sprite = portrait;
        }

        public void PlaceAt(Vector2 position) => _motion.PlaceAt(position);

        // from の部屋から to の部屋へ転送する。分解し終えてパケットが飛び始めた時点で onDeparted を、
        // 着いてキャラクターに戻り始めた時点で onArrived を呼ぶ。画面が見えてから呼ぶこと（覆いの下で分解が進まないように）
        public void PlayTravel(Vector2 from, Vector2 to, Action onArrived, Action onDeparted = null)
        {
            _onArrived = onArrived;
            _onDeparted = onDeparted;
            _motion.Play(from, to);
        }
    }
}
