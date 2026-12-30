using UnityEngine;

namespace ToriStudio.ScreenSheets
{
    /// <summary>
    /// Canvas をカメラの Screen Space - Camera にする。カメラの無い Canvas は Overlay 扱いで SortingLayer を無視するので、書き換える前に繋ぐこと。
    /// </summary>
    internal static class CanvasCameraBindHelper
    {
        // canvas を camera に繋ぐ。もう繋がっていれば何もしない。入れ子の Canvas は親に従うので繋がない
        internal static void Bind(Canvas canvas, Camera camera)
        {
            // 親をたどる IsRootCanvas より軽いので、もう繋がっていれば先に飛ばす（ウインドウは開くたびに書き換える）
            if (IsBoundTo(canvas, camera)) return;
            if (!IsRootCanvas(canvas)) return;
            canvas.renderMode = RenderMode.ScreenSpaceCamera;
            canvas.worldCamera = camera;
        }

        private static bool IsBoundTo(
            Canvas canvas,
            Camera camera) => canvas.renderMode == RenderMode.ScreenSpaceCamera && canvas.worldCamera == camera;

        // 非アクティブな Canvas では isRootCanvas が当てにならないので、親に Canvas があるかで見る
        private static bool IsRootCanvas(Canvas canvas)
        {
            var parent = canvas.transform.parent;
            return parent == null || parent.GetComponentInParent<Canvas>(true) == null;
        }
    }
}
