using System.Collections.Generic;
using R3;
using UnityEngine;
using ToriStudio.Framework2D.VContainer;
using ToriStudio.MemoryRogue.Features.Cards;
using ToriStudio.MemoryRogue.Features.Palette;
using ToriStudio.MemoryRogue.Foundation.Views;

namespace ToriStudio.MemoryRogue.Window.CardCollection.Views
{
    /// <summary>
    /// コマンドコレクションのウインドウ（CardCollectionWindow.prefab）。一覧、拡大表示、絞り込みのタブを持つ。
    /// タブの数はパックの数で変わるので _filterTemplate を複製して並べる。何を並べるかは Presenter が決める。
    /// 見るだけのウインドウなので、背面のクリックでも閉じる。
    /// </summary>
    public sealed class CardCollectionWindowView : ClosableWindowViewBase
    {
        [SerializeField] private CommonText _titleText;
        [SerializeField] private CommonText _headerText;
        [SerializeField] private CommonText _progressText;
        [SerializeField] private CommonScrollList _list;
        [SerializeField] private CardListDetailView _detail;

        [Header("絞り込みのタブ")]
        [SerializeField] private CommonButton _filterTemplate;
        // タブは localScale で縮めてあるので、見た目の幅で
        [SerializeField] private float _filterSpacing = 150f;
        [SerializeField] private GamePalette _palette;

        private readonly List<CommonButton> _filterButtons = new List<CommonButton>();
        private readonly List<CommonText> _filterLabels = new List<CommonText>();

        private readonly Subject<int> _filterClicked = new Subject<int>();
        public Observable<int> FilterClicked => _filterClicked;

        public CommonScrollList List => _list;
        public CardListDetailView Detail => _detail;

        public void SetTexts(string title, string header, string close)
        {
            _titleText.SetText(title);
            _headerText.SetText(header);
            SetCloseText(close);
        }

        public void SetProgress(string progress)
        {
            _progressText.SetText(progress);
        }

        public void SetFilters(IReadOnlyList<string> labels)
        {
            while (_filterButtons.Count < labels.Count)
            {
                AddFilterButton();
            }
            for (int i = 0; i < _filterButtons.Count; i++)
            {
                bool used = i < labels.Count;
                _filterButtons[i].gameObject.SetActive(used);
                if (used)
                {
                    _filterLabels[i].SetText(labels[i]);
                }
            }
        }

        public void SetSelectedFilter(int index)
        {
            for (int i = 0; i < _filterLabels.Count; i++)
            {
                _filterLabels[i].color = _palette.GetTabColor(i == index);
            }
        }

        public override void Open()
        {
            base.Open();
            _list.FitColumnsToWidth();
        }

        private void AddFilterButton()
        {
            int index = _filterButtons.Count;
            var button = index == 0
                ? _filterTemplate
                : ManagedComponentInitializeHelper.Instantiate(_filterTemplate, _filterTemplate.transform.parent);
            if (index > 0)
            {
                var rt = (RectTransform)button.transform;
                rt.anchoredPosition = ((RectTransform)_filterTemplate.transform).anchoredPosition + new Vector2(
                    _filterSpacing * index,
                    0f);
                button.name = $"{_filterTemplate.name}{index}";
            }
            button.RegisterClick(() => HandleFilter(index));
            _filterButtons.Add(button);
            _filterLabels.Add(button.GetComponentInChildren<CommonText>(true));
        }

        // 閉じる途中の押下は伝えない
        private void HandleFilter(int index)
        {
            if (IsOpen)
            {
                _filterClicked.OnNext(index);
            }
        }
    }
}
