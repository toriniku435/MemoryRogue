using UnityEngine;
using ToriStudio.Framework2D.VContainer;

namespace ToriStudio.MemoryRogue.Foundation.Views
{
    /// <summary>
    /// ウインドウが閉じて線に潰れたとき、その線から散る電子の粒。全ウインドウで1つを使い回す（GameBoot の常駐の部品）。
    /// システムのシートで描くので、ウインドウのシートを外した後も散り終わるまで描かれる。
    /// 続けて閉じても前の粒が消えないよう、粒は流しっぱなしにして（放出は 0）、Play のたびに Emit で出す。
    /// </summary>
    [RequireComponent(typeof(Canvas))]
    public sealed class WindowDissolveBurst : ManagedComponentBase
    {
        [SerializeField] private ParticleSystem _particles;
        [Tooltip("1回に出す粒の数")]
        [SerializeField][Min(1)] private int _count = 40;

        private static WindowDissolveBurst _instance;
        private readonly Vector3[] _corners = new Vector3[4];
        private Canvas _canvas;
        private RectTransform _root;

        // システムのシートが有効になり、Canvas がカメラに繋がった後に GameBoot が呼ぶ
        protected override void OnInitialize()
        {
            _instance = this;
            _canvas = GetComponent<Canvas>();
            _root = (RectTransform)transform;
            _particles.Play();
        }

        // 起動前は何もしない
        public static void Play(RectTransform window)
        {
            if (_instance != null)
            {
                _instance.Emit(window);
            }
        }

        private void Emit(RectTransform window)
        {
            var windowCanvas = window.GetComponentInParent<Canvas>();
            if (windowCanvas == null) return;
            var windowCamera = windowCanvas.rootCanvas.worldCamera;

            // 線の左端と右端を、画面を経てこの Canvas の座標に直す
            window.GetWorldCorners(_corners);
            var left = (_corners[0] + _corners[1]) * 0.5f;
            var right = (_corners[2] + _corners[3]) * 0.5f;
            if (!TryToLocal(RectTransformUtility.WorldToScreenPoint(windowCamera, left), out var localLeft)) return;
            if (!TryToLocal(RectTransformUtility.WorldToScreenPoint(windowCamera, right), out var localRight)) return;

            _particles.transform.localPosition = (localLeft + localRight) * 0.5f;
            var shape = _particles.shape;
            shape.radius = Mathf.Max(1f, (localRight.x - localLeft.x) * 0.5f);
            _particles.Emit(_count);
        }

        private bool TryToLocal(Vector2 screen, out Vector2 local)
        {
            return RectTransformUtility.ScreenPointToLocalPointInRectangle(
                _root,
                screen,
                _canvas.worldCamera,
                out local);
        }
    }
}
