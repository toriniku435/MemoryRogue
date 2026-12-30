using System;
using UnityEngine;
using UnityEngine.Rendering;

namespace ToriStudio.ScreenSheets
{
    /// <summary>
    /// SortingLayer の書き換え対象を集め、書き換える。ID の変換と Canvas のカメラへの繋ぎ方は呼び出し側から受け取る。
    /// </summary>
    internal static class SortingLayerRewriteHelper
    {
        internal delegate int LayerIdMapper(int sourceLayerId, int sheetIndex);

        // root 以下の Renderer / Canvas / SortingGroup を集める。子に ScreenSheet があれば、その配下には入らない（入れ子のシートは自分で書き換える）。
        // root 自身はシートでもよい
        internal static SortingLayerTargets Collect(Transform root)
        {
            var targets = new SortingLayerTargets();
            CollectInto(root, targets);
            return targets;
        }

        // 対象の SortingLayer の ID を layerIdMapper で書き換える。Canvas は先に bindCanvas でカメラに繋ぐ
        // （カメラの無い Canvas は Overlay 扱いで SortingLayer を無視する）
        internal static void Rewrite(
            SortingLayerTargets targets,
            int sheetIndex,
            LayerIdMapper layerIdMapper,
            Action<Canvas> bindCanvas)
        {
            foreach (var renderer in targets.Renderers)
            {
                if (renderer == null) continue;
                renderer.sortingLayerID = layerIdMapper(renderer.sortingLayerID, sheetIndex);
            }

            foreach (var canvas in targets.Canvases)
            {
                if (canvas == null) continue;

                bindCanvas.Invoke(canvas);

                canvas.sortingLayerID = layerIdMapper(canvas.sortingLayerID, sheetIndex);
            }

            foreach (var group in targets.SortingGroups)
            {
                if (group == null) continue;
                group.sortingLayerID = layerIdMapper(group.sortingLayerID, sheetIndex);
            }
        }

        private static void CollectInto(Transform node, SortingLayerTargets targets)
        {
            targets.Renderers.AddRange(node.GetComponents<Renderer>());
            targets.Canvases.AddRange(node.GetComponents<Canvas>());
            targets.SortingGroups.AddRange(node.GetComponents<SortingGroup>());
            for (int i = 0; i < node.childCount; i++)
            {
                var child = node.GetChild(i);
                if (child.TryGetComponent<ScreenSheet>(out _)) continue;
                CollectInto(child, targets);
            }
        }
    }
}
