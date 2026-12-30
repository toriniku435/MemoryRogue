using System.Collections.Generic;
using R3;
using UnityEngine;
using ToriStudio.Framework2D.VContainer;
using ToriStudio.WindowHosting;
using ToriStudio.MemoryRogue.Common.Localization;
using ToriStudio.MemoryRogue.Common.PackageImpl.WindowHosting;
using ToriStudio.MemoryRogue.Features.Cards;
using ToriStudio.MemoryRogue.Window.BattlePile.Views;

namespace ToriStudio.MemoryRogue.Window.BattlePile.Presenters
{
    /// <summary>
    /// 捨て札・パージの中身の一覧ウインドウを受け持つ（1つのウインドウを2つの山で使い回す）。山に入った順に並べ、
    /// カーソルを合わせたカードを右に大きく出す。中身は開いた時点のもので、開いている間に山が変わっても直さない。
    /// 山札（コマンドデッキ）は引く順が分かってしまうので開かない。
    /// </summary>
    public sealed class BattlePileWindowPresenter : PresenterBase, IWindowPresenter<BattlePileShowData>
    {
        private readonly BattlePileWindowView _window;

        // 同じカードが何枚あっても印は1枚だけに付けるので、何番目かで持つ
        private BattlePileKind _pile;
        private CardData _selected;
        private int _selectedIndex = -1;
        private IReadOnlyList<CardData> _cards = new CardData[0];

        public bool IsOpen => _window.IsOpen;

        public BattlePileWindowPresenter(BattlePileWindowView window)
        {
            _window = window;
        }

        protected override void OnInitialize()
        {
            _window.CloseRequested.Subscribe(_ => Close()).AddTo(Disposables);
            _window.List.Initialize(BindItem);
        }

        protected override void OnDispose()
        {
            _window.List.Dispose();
        }

        protected override void OnLocaleChanged()
        {
            if (!_window.IsOpen) return;
            ApplyTexts();
            _window.List.Refresh();
            if (_selected != null)
            {
                _window.Detail.Show(_selected, true);
            }
        }

        public void HideImmediate()
        {
            _window.HideImmediate();
        }

        public void Open(BattlePileShowData data)
        {
            _pile = data.Pile;
            _cards = data.Cards;
            _selected = null;
            _selectedIndex = -1;
            ApplyTexts();
            _window.Detail.Hide();
            if (!_window.IsOpen)
            {
                _window.Open();
            }
            _window.List.SetItemCount(_cards.Count);
            _window.List.ScrollToStart();
        }

        public void Close()
        {
            _window.Close();
        }

        private void ApplyTexts()
        {
            bool discard = _pile == BattlePileKind.Discard;
            string name = LocalizationHelper.GetUiText(discard ? UiTextKey.DiscardPile : UiTextKey.PurgePile);
            _window.SetTexts(
                discard ? "// ARCHIVE" : "// PURGED",
                name,
                LocalizationHelper.GetUiText(UiTextKey.CollectionCards),
                LocalizationHelper.GetUiText(UiTextKey.Close));
            _window.SetCount(string.Format(LocalizationHelper.GetUiText(UiTextKey.PileCount), _cards.Count));
        }

        private void BindItem(int index, RectTransform item)
        {
            if (index < 0 || index >= _cards.Count) return;
            bool selected = index == _selectedIndex;
            item.GetComponent<CardListItemView>().Bind(
                _cards[index],
                true,
                selected,
                card => HandleHovered(index, card));
        }

        private void HandleHovered(int index, CardData card)
        {
            if (card == null || index == _selectedIndex) return;
            _selectedIndex = index;
            _selected = card;
            _window.Detail.Show(card, true);
            _window.List.Refresh();
        }
    }
}
