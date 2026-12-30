using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using ToriStudio.Framework2D.VContainer;

namespace ToriStudio.MemoryRogue.Foundation.Views
{
    /// <summary>
    /// 縦スクロールのグリッド。表示範囲に入っている分だけ要素を作り、画面外に出たものは使い回す。中身の型は知らず、
    /// 枠に何を描くかは Initialize で渡すコールバックに任せる。全要素が同じ大きさのリストだけを扱う（可変高さには対応しない）。
    /// </summary>
    [RequireComponent(typeof(ScrollRect))]
    public sealed class CommonScrollList : ManagedComponentBase
    {
        // スクロール中に欠けて見えないよう、端で見切れている行の分だけ余分に出しておく
        private const int ExtraRows = 1;

        [SerializeField] private ScrollRect _scrollRect;
        [SerializeField] private RectTransform _viewport;
        [SerializeField] private RectTransform _content;
        [SerializeField] private RectTransform _itemPrefab;

        [SerializeField] private Vector2 _cellSize = new Vector2(200f, 280f);
        [SerializeField] private Vector2 _spacing = new Vector2(16f, 16f);
        [SerializeField][Min(1)] private int _columns = 3;

        private readonly List<RectTransform> _pool = new List<RectTransform>();
        private readonly Dictionary<int, RectTransform> _activeItems = new Dictionary<int, RectTransform>();

        private Action<int, RectTransform> _onBindItem;
        private int _itemCount;

        // 新しい要素が来たときに、下へ追いかけるかどうかの判断に使う
        public bool IsAtEnd => _content.anchoredPosition.y >= MaxScrollY - 1f;

        private float RowHeight => _cellSize.y + _spacing.y;

        // 中身が表示枠より短い場合は動かさない
        private float MaxScrollY => Mathf.Max(0f, _content.sizeDelta.y - _viewport.rect.height);

        protected override void OnInitialize()
        {
            _scrollRect.onValueChanged.AddListener(HandleScrolled);
        }

        // 枠（第2引数）に、何番目の要素（第1引数）を描くか
        public void Initialize(Action<int, RectTransform> onBindItem)
        {
            _onBindItem = onBindItem;
            Initialize();
        }

        public void Dispose()
        {
            _scrollRect.onValueChanged.RemoveListener(HandleScrolled);
        }

        // 中身が変わったときは毎回これを呼ぶ
        public void SetItemCount(int itemCount)
        {
            _itemCount = Mathf.Max(0, itemCount);

            int rowCount = Mathf.CeilToInt(_itemCount / (float)_columns);
            _content.sizeDelta = new Vector2(_content.sizeDelta.x, Mathf.Max(0f, rowCount * RowHeight - _spacing.y));

            // 件数が減って表示位置が行き過ぎている場合に備えて、先頭側へ寄せ直す
            if (_content.anchoredPosition.y > MaxScrollY)
            {
                _content.anchoredPosition = new Vector2(_content.anchoredPosition.x, MaxScrollY);
            }

            Refresh();
        }

        // 列数が変わったら並べ直す
        public void FitColumnsToWidth()
        {
            int fit = Mathf.Max(1, Mathf.FloorToInt((_viewport.rect.width + _spacing.x) / (_cellSize.x + _spacing.x)));
            if (fit == _columns) return;
            _columns = fit;
            SetItemCount(_itemCount);
        }

        public void ScrollToStart()
        {
            _scrollRect.StopMovement();
            _content.anchoredPosition = new Vector2(_content.anchoredPosition.x, 0f);
            Refresh();
        }

        public void ScrollToEnd()
        {
            _scrollRect.StopMovement();
            _content.anchoredPosition = new Vector2(_content.anchoredPosition.x, MaxScrollY);
            Refresh();
        }

        public void Refresh()
        {
            int firstRow = Mathf.Max(0, Mathf.FloorToInt(_content.anchoredPosition.y / RowHeight));
            int visibleRows = Mathf.CeilToInt(_viewport.rect.height / RowHeight) + ExtraRows;

            int firstIndex = firstRow * _columns;
            int lastIndex = Mathf.Min(_itemCount - 1, (firstRow + visibleRows) * _columns - 1);

            var recycled = new List<int>();
            foreach (var pair in _activeItems)
            {
                if (pair.Key < firstIndex || pair.Key > lastIndex)
                {
                    recycled.Add(pair.Key);
                }
            }

            foreach (var index in recycled)
            {
                var item = _activeItems[index];
                item.gameObject.SetActive(false);
                _pool.Add(item);
                _activeItems.Remove(index);
            }

            for (int index = firstIndex; index <= lastIndex; index++)
            {
                if (!_activeItems.TryGetValue(index, out var item))
                {
                    item = TakeFromPool();
                    _activeItems.Add(index, item);
                }

                item.anchoredPosition = PositionOf(index);
                _onBindItem?.Invoke(index, item);
            }
        }

        private Vector2 PositionOf(int index)
        {
            int row = index / _columns;
            int column = index % _columns;

            // Content は左上基準、要素は中心基準で置く
            return new Vector2(
                column * (_cellSize.x + _spacing.x) + _cellSize.x / 2f,
                -(row * RowHeight) - _cellSize.y / 2f);
        }

        private RectTransform TakeFromPool()
        {
            if (_pool.Count > 0)
            {
                var pooled = _pool[_pool.Count - 1];
                _pool.RemoveAt(_pool.Count - 1);
                pooled.gameObject.SetActive(true);
                return pooled;
            }

            var created = ManagedComponentInitializeHelper.Instantiate(_itemPrefab, _content);
            created.anchorMin = new Vector2(0f, 1f);
            created.anchorMax = new Vector2(0f, 1f);
            created.pivot = new Vector2(0.5f, 0.5f);
            created.sizeDelta = _cellSize;
            return created;
        }

        private void HandleScrolled(Vector2 _)
        {
            Refresh();
        }
    }
}
