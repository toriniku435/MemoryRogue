using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace ToriStudio.ScreenSheets
{
    /// <summary>SortingLayer を書き換える対象（SortingLayerRewriteHelper.Collect の結果）。シートが開くたびに取り直す</summary>
    internal sealed class SortingLayerTargets
    {
        internal readonly List<Renderer> Renderers = new List<Renderer>();
        internal readonly List<Canvas> Canvases = new List<Canvas>();
        internal readonly List<SortingGroup> SortingGroups = new List<SortingGroup>();

        // other のうち、まだ持っていないものを足す（同じものが何度有効になっても重ならない）
        internal void AddRange(SortingLayerTargets other)
        {
            AddMissing(Renderers, other.Renderers);
            AddMissing(Canvases, other.Canvases);
            AddMissing(SortingGroups, other.SortingGroups);
        }

        // 破棄されたものを除く（Unity の破棄済みオブジェクトは == null になる）
        internal void RemoveDestroyed()
        {
            Renderers.RemoveAll(renderer => renderer == null);
            Canvases.RemoveAll(canvas => canvas == null);
            SortingGroups.RemoveAll(group => group == null);
        }

        private void AddMissing<T>(List<T> list, List<T> items)
        {
            foreach (var item in items)
            {
                if (!list.Contains(item))
                {
                    list.Add(item);
                }
            }
        }
    }
}
