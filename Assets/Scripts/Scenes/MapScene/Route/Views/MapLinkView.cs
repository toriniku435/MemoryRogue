using UnityEngine;
using ToriStudio.Framework2D.VContainer;
using ToriStudio.MemoryRogue.Foundation.VisualMotion;

namespace ToriStudio.MemoryRogue.MapScene.Route
{
    /// <summary>
    /// 部屋と部屋をつなぐデータバスの配線1本の表示。光らせるかは MapRouteRooms が決める。
    /// </summary>
    public sealed class MapLinkView : ManagedComponentBase
    {
        [SerializeField] private RouteLinkMotion _motion = new RouteLinkMotion();

        protected override void OnInitialize()
        {
        }

        public void Connect(Vector2 from, Vector2 to)
        {
            LineSegmentHelper.Between(from, to, out var center, out float length, out float angle);
            var rt = (RectTransform)transform;
            rt.anchoredPosition = center;
            rt.sizeDelta = new Vector2(length, rt.sizeDelta.y);
            rt.localRotation = Quaternion.Euler(0f, 0f, angle);
        }

        public void SetLit(bool isLit)
        {
            _motion.SetLit(isLit);
        }
    }
}
