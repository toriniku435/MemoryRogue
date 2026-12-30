using System.Collections.Generic;
using R3;
using UnityEngine;
using ToriStudio.Framework2D.VContainer;
using ToriStudio.MemoryRogue.Foundation.Views;

namespace ToriStudio.MemoryRogue.Window.Menu.Views
{
    /// <summary>
    /// ボタンを縦に並べるだけのウインドウ（MenuWindow.prefab）。項目は _itemTemplate を数だけ複製して並べ、ウインドウの高さも伸ばす
    /// （タイトルは上端、閉じるボタンは下端に付いているので一緒に動く）。押されたこと・閉じたいことを伝えるだけ。
    /// </summary>
    public sealed class MenuWindowView : ClosableWindowViewBase
    {
        [SerializeField] private CommonText _titleText;
        [SerializeField] private RectTransform _windowRect;
        [SerializeField] private MenuItemView _itemTemplate;
        // 中心から中心
        [SerializeField] private float _itemSpacing = 120f;
        [SerializeField] private float _itemCenterY = 10f;
        // ウインドウの高さ = これ + 項目数 × 間隔
        [SerializeField] private float _framePadding = 320f;

        private readonly List<MenuItemView> _items = new List<MenuItemView>();

        private readonly Subject<int> _itemClicked = new Subject<int>();
        public Observable<int> ItemClicked => _itemClicked;

        protected override void OnInitializeWindow()
        {
            _itemTemplate.gameObject.SetActive(false);
        }

        public void SetItemCount(int count)
        {
            while (_items.Count < count)
            {
                var item = ManagedComponentInitializeHelper.Instantiate(_itemTemplate, _itemTemplate.transform.parent);
                item.transform.SetSiblingIndex(_itemTemplate.transform.GetSiblingIndex() + 1 + _items.Count);
                int index = _items.Count;
                item.Clicked.Subscribe(_ => HandleItem(index));
                _items.Add(item);
            }
            for (int i = 0; i < _items.Count; i++)
            {
                _items[i].gameObject.SetActive(i < count);
                _items[i].RectTransform.anchoredPosition = new Vector2(
                    0f,
                    _itemCenterY + ((count - 1) * 0.5f - i) * _itemSpacing);
            }
            _windowRect.sizeDelta = new Vector2(_windowRect.sizeDelta.x, _framePadding + count * _itemSpacing);
        }

        public MenuItemView GetItem(int index)
        {
            return _items[index];
        }

        public void SetTexts(string title, string close)
        {
            _titleText.SetText(title);
            SetCloseText(close);
        }

        // 閉じる途中の押下は伝えない
        private void HandleItem(int index)
        {
            if (IsOpen)
            {
                _itemClicked.OnNext(index);
            }
        }
    }
}
