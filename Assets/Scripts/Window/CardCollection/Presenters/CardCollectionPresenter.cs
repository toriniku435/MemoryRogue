using System;
using System.Collections.Generic;
using R3;
using UnityEngine;
using ToriStudio.Framework2D.VContainer;
using ToriStudio.WindowHosting;
using ToriStudio.MemoryRogue.Features.CardPacks;
using ToriStudio.MemoryRogue.Features.Cards;
using ToriStudio.MemoryRogue.Foundation.Localization;
using ToriStudio.MemoryRogue.Window.CardCollection.Models;
using ToriStudio.MemoryRogue.Window.CardCollection.Views;

namespace ToriStudio.MemoryRogue.Window.CardCollection.Presenters
{
    /// <summary>
    /// コマンドコレクションのウインドウを受け持つ Presenter。開くたびに手に入れたことがあるカードを聞き直してモデルを作り、
    /// タブでリストを並べ直し、カーソルを合わせたカードを拡大表示に出す。手に入れたことの無いカードを伏せるのは View。
    /// </summary>
    public sealed class CardCollectionPresenter : PresenterBase, IWindowPresenter<EmptyShowData>
    {
        private readonly CardCollectionWindowView _view;
        private readonly IReadOnlyList<CardPackData> _packs;
        private readonly IReadOnlyList<CardData> _allCards;
        private readonly Func<ISet<string>> _getDiscoveredIds;

        private CardCollectionModel _model;
        private IDisposable _modelSubscription;
        private CardData _selected;

        public bool IsOpen => _view.IsOpen;

        // 開くたびに聞き直す
        public CardCollectionPresenter(
            CardCollectionWindowView view,
            IReadOnlyList<CardPackData> packs,
            IReadOnlyList<CardData> allCards,
            Func<ISet<string>> getDiscoveredIds)
        {
            _view = view;
            _packs = packs ?? new CardPackData[0];
            _allCards = allCards ?? new CardData[0];
            _getDiscoveredIds = getDiscoveredIds;
        }

        protected override void OnInitialize()
        {
            _view.FilterClicked.Subscribe(HandleFilterClicked).AddTo(Disposables);
            _view.CloseRequested.Subscribe(_ => Close()).AddTo(Disposables);
            _view.List.Initialize(BindItem);
            // 開く前に並べておけば、開いたときのレイヤーの切り替えにそのまま乗る
            ApplyTexts();
        }

        protected override void OnDispose()
        {
            _view.List.Dispose();
            _modelSubscription?.Dispose();
        }

        protected override void OnLocaleChanged()
        {
            ApplyTexts();
            if (_model == null) return;
            _view.List.Refresh();
            if (_selected != null)
            {
                _view.Detail.Show(_selected, _model.IsDiscovered(_selected));
            }
        }

        public void HideImmediate()
        {
            _view.HideImmediate();
        }

        public void Open(EmptyShowData _)
        {
            _modelSubscription?.Dispose();
            _model = CreateModel();
            _modelSubscription = _model.Changed.Subscribe(_ => HandleModelChanged());
            _selected = null;

            ApplyTexts();
            _view.Detail.Hide();
            _view.Open();
            HandleModelChanged();
        }

        public void Close()
        {
            _view.Close();
        }

        private CardCollectionModel CreateModel()
        {
            var packFilters = new List<IReadOnlyList<CardData>>();
            foreach (var pack in _packs)
            {
                packFilters.Add(pack.DistinctCards);
            }
            return new CardCollectionModel(_allCards, packFilters, _getDiscoveredIds.Invoke());
        }

        private void ApplyTexts()
        {
            _view.SetTexts(
                LocalizationHelper.GetUiText(UiTextKey.CardCollection),
                LocalizationHelper.GetUiText(UiTextKey.CollectionCards),
                LocalizationHelper.GetUiText(UiTextKey.Close));

            var labels = new List<string> { LocalizationHelper.GetUiText(UiTextKey.CollectionFilterAll) };
            foreach (var pack in _packs)
            {
                labels.Add(CardPackTextHelper.GetName(pack));
            }
            _view.SetFilters(labels);
            _view.SetSelectedFilter(_model != null ? _model.SelectedFilter : 0);

            if (_model != null)
            {
                _view.SetProgress(string.Format(
                    LocalizationHelper.GetUiText(UiTextKey.CollectionProgress),
                    _model.DiscoveredCount,
                    _model.TotalCount));
            }
        }

        private void HandleFilterClicked(int index)
        {
            _model?.SelectFilter(index);
        }

        private void HandleModelChanged()
        {
            _view.SetSelectedFilter(_model.SelectedFilter);
            _view.SetProgress(string.Format(
                LocalizationHelper.GetUiText(UiTextKey.CollectionProgress),
                _model.DiscoveredCount,
                _model.TotalCount));
            _view.List.SetItemCount(_model.Entries.Count);
            _view.List.ScrollToStart();
        }

        private void BindItem(int index, RectTransform item)
        {
            if (_model == null || index < 0 || index >= _model.Entries.Count) return;
            var entry = _model.Entries[index];
            item.GetComponent<CardListItemView>().Bind(
                entry.Card,
                entry.IsDiscovered,
                entry.Card == _selected,
                HandleHovered);
        }

        private void HandleHovered(CardData card)
        {
            if (card == null || card == _selected || _model == null) return;
            _selected = card;
            _view.Detail.Show(card, _model.IsDiscovered(card));
            _view.List.Refresh();
        }
    }
}
