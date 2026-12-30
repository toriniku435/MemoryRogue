using System;
using System.Collections.Generic;
using UnityEngine;
using ToriStudio.Framework2D.VContainer;

namespace ToriStudio.MemoryRogue.MapScene.Route
{
    /// <summary>
    /// マップの部屋と配線を、今のページと前後のページの分だけ出し、状態を塗る（MapPresenter の部品）。
    /// 範囲から外れたものはプールへ戻して使い回すので、何百階層進んでも数は増えない。
    /// </summary>
    public sealed class MapRouteRooms
    {
        // 横長の画面では隣のページが見えるので、前後のページも出す
        private const int PagesAround = 1;

        private readonly RouteViews _views;
        private readonly MapRouteLayout _layout;
        private readonly int? _stageCount;

        // 配線 i は部屋 i と i + 1 をつなぐ
        private readonly Dictionary<int, MapCellView> _activeCells = new Dictionary<int, MapCellView>();
        private readonly Dictionary<int, MapLinkView> _activeLinks = new Dictionary<int, MapLinkView>();
        private readonly List<MapCellView> _cellPool = new List<MapCellView>();
        private readonly List<MapLinkView> _linkPool = new List<MapLinkView>();

        public MapRouteRooms(RouteViews views, MapRouteLayout layout, int? stageCount)
        {
            _views = views;
            _layout = layout;
            _stageCount = stageCount;
        }

        public RectTransform CellTransformOf(int index)
        {
            return _activeCells.TryGetValue(index, out var cell) ? cell.RectTransform : null;
        }

        public void Refresh(int currentIndex)
        {
            if (_layout.HasRooms)
            {
                Place(_layout.PlayerCellIndex(currentIndex));
            }
            foreach (var pair in _activeCells)
            {
                pair.Value.SetState(isCleared: pair.Key < currentIndex, isCurrent: pair.Key == currentIndex);
            }
            foreach (var pair in _activeLinks)
            {
                pair.Value.SetLit(pair.Key < currentIndex);
            }
        }

        private void Place(int currentCell)
        {
            int page = MapRouteLayout.PageOf(currentCell);
            var range = MapPageRangeHelper.GetRange(page, PagesAround, MapRouteLayout.PageSize, _stageCount);
            bool IsShown(int index) => index >= range.First && index < range.End;

            Recycle(_activeCells, _cellPool, index => !IsShown(index));
            // 配線は両端の部屋が出ている間だけ出す
            Recycle(_activeLinks, _linkPool, index => !IsShown(index) || !IsShown(index + 1));

            for (int i = range.First; i < range.End; i++)
            {
                if (!_activeCells.ContainsKey(i))
                {
                    var cell = Take(_cellPool, _views.CellViewPrefab, _views.CellParent);
                    cell.RectTransform.anchoredPosition = _layout.CellPosition(i);
                    cell.SetNumber(i + 1);
                    _activeCells.Add(i, cell);
                }
                if (!IsShown(i + 1) || _activeLinks.ContainsKey(i)) continue;
                var link = Take(_linkPool, _views.LinkViewPrefab, _views.LinkParent);
                link.Connect(_layout.CellPosition(i), _layout.CellPosition(i + 1));
                _activeLinks.Add(i, link);
            }

            // ページ送りのスクロール中は、流し終わりに任せる
            if (!_views.RouteScroll.IsPlaying)
            {
                _views.RouteScroll.SetOffset(_layout.PageOffset(page));
            }
        }

        private void Recycle<T>(Dictionary<int, T> active, List<T> pool, Func<int, bool> isOutside) where T : Component
        {
            var removed = new List<int>();
            foreach (var pair in active)
            {
                if (isOutside.Invoke(pair.Key))
                {
                    removed.Add(pair.Key);
                }
            }
            foreach (var index in removed)
            {
                var view = active[index];
                view.gameObject.SetActive(false);
                pool.Add(view);
                active.Remove(index);
            }
        }

        private T Take<T>(List<T> pool, T prefab, Transform parent) where T : ManagedComponentBase
        {
            if (pool.Count == 0)
            {
                return ManagedComponentInitializeHelper.Instantiate(prefab, parent);
            }
            var view = pool[pool.Count - 1];
            pool.RemoveAt(pool.Count - 1);
            view.gameObject.SetActive(true);
            return view;
        }
    }
}
