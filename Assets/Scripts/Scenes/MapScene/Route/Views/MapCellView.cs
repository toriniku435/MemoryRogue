using UnityEngine;
using ToriStudio.Framework2D.VContainer;
using ToriStudio.MemoryRogue.Foundation.Views;
using ToriStudio.MemoryRogue.Foundation.VisualMotion;

namespace ToriStudio.MemoryRogue.MapScene.Route
{
    /// <summary>
    /// マップの部屋1つ分の表示: 何層目か、飾りのアドレス、踏破済み / 現在地 / 未到達の色（現在地は縁を脈打たせる）。
    /// どの状態かは MapRouteRooms が決める。
    /// </summary>
    public sealed class MapCellView : ManagedComponentBase
    {
        [SerializeField] private CommonText _numberText;
        // 未設定でもよい
        [SerializeField] private CommonText _addressText;
        [SerializeField] private RoomStateMotion _state = new RoomStateMotion();

        public RectTransform RectTransform => (RectTransform)transform;

        protected override void OnInitialize()
        {
        }

        protected override void OnUpdate()
        {
            _state.Apply(Time.unscaledTime);
        }

        public void SetNumber(int number)
        {
            _numberText.SetText(number.ToString("00"));
            if (_addressText != null)
            {
                _addressText.SetText(FormatAddress(number));
            }
        }

        // 下4桁だけを出すので、256階層ごとに 0x0000 へ戻る（そのまま int で掛けると深い階層であふれてマイナスになる）
        public static string FormatAddress(int number)
        {
            return $"0x{(number & 0xFF) << 8:X4}";
        }

        public void SetState(bool isCleared, bool isCurrent)
        {
            _state.SetState(_numberText, isCleared, isCurrent);
        }
    }
}
