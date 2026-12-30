using UnityEngine;
using ToriStudio.Framework2D.VContainer;

namespace ToriStudio.MemoryRogue.Foundation.Views
{
    /// <summary>
    /// 画面いっぱいの RectTransform を端末のセーフエリアに縮める（端や隅に寄せる HUD をこの下に置くとノッチに隠れない）。
    /// 親が画面全体を覆っていること（アンカーを画面に対する割合で決めるので、小さいとずれる）。書き換えるのは再生中だけ。
    /// Device Simulator が差し替えるのは UnityEngine.Device.Screen だけなので、そちらを読む。
    /// </summary>
    [RequireComponent(typeof(RectTransform))]
    public sealed class SafeAreaFitter : ManagedComponentBase
    {
        private RectTransform _rectTransform;
        private Rect _appliedSafeArea;
        private Vector2Int _appliedScreenSize;

        protected override void OnInitialize()
        {
            _rectTransform = (RectTransform)transform;
            Apply();
        }

        // 180度回すとノッチが反対側へ移るが画面の大きさは変わらず、OnRectTransformDimensionsChange だけでは取りこぼすので、
        // 毎フレーム確かめる（変わったときだけ付け直す）
        protected override void OnUpdate()
        {
            var screenSize = new Vector2Int(UnityEngine.Device.Screen.width, UnityEngine.Device.Screen.height);
            if (UnityEngine.Device.Screen.safeArea == _appliedSafeArea && screenSize == _appliedScreenSize) return;
            Apply();
        }

        // 画面の大きさが 0 なら画面全体
        public static void CalculateAnchors(
            Rect safeArea,
            Vector2Int screenSize,
            out Vector2 anchorMin,
            out Vector2 anchorMax)
        {
            if (screenSize.x <= 0 || screenSize.y <= 0)
            {
                anchorMin = Vector2.zero;
                anchorMax = Vector2.one;
                return;
            }

            anchorMin = new Vector2(
                Mathf.Clamp01(safeArea.xMin / screenSize.x),
                Mathf.Clamp01(safeArea.yMin / screenSize.y));
            anchorMax = new Vector2(
                Mathf.Clamp01(safeArea.xMax / screenSize.x),
                Mathf.Clamp01(safeArea.yMax / screenSize.y));
        }

        private void Apply()
        {
            _appliedSafeArea = UnityEngine.Device.Screen.safeArea;
            _appliedScreenSize = new Vector2Int(UnityEngine.Device.Screen.width, UnityEngine.Device.Screen.height);

            CalculateAnchors(_appliedSafeArea, _appliedScreenSize, out var anchorMin, out var anchorMax);
            _rectTransform.anchorMin = anchorMin;
            _rectTransform.anchorMax = anchorMax;
            _rectTransform.offsetMin = Vector2.zero;
            _rectTransform.offsetMax = Vector2.zero;
        }
    }
}
