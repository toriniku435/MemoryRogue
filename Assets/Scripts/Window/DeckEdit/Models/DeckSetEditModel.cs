using System.Collections.Generic;
using R3;
using ToriStudio.MemoryRogue.Features.Cards;

namespace ToriStudio.MemoryRogue.Window.DeckEdit.Models
{
    /// <summary>
    /// 複数のデッキをまとめて編集する状態。デッキごとに DeckEditModel を持ち、どれも同じ所持カードから組む（取り合わない）。
    /// 編集中のデッキ（Selected）と戦闘で使うデッキ（ActiveIndex）は別。個数を確かめるのは保存のときで、アクティブなデッキだけ。
    /// </summary>
    public sealed class DeckSetEditModel
    {
        private readonly List<DeckEditModel> _decks = new List<DeckEditModel>();

        private readonly int _initialActiveIndex;

        private readonly Subject<Unit> _deckChanged = new Subject<Unit>();
        public Observable<Unit> DeckChanged => _deckChanged;

        // 選んでいるデッキは問わない
        public bool IsDirty
        {
            get
            {
                if (_activeIndex.Value != _initialActiveIndex) return true;
                foreach (var deck in _decks)
                {
                    if (deck.IsDirty) return true;
                }
                return false;
            }
        }

        public int SlotCount => _decks.Count;

        private readonly ReactiveProperty<int> _selectedIndex;
        public ReadOnlyReactiveProperty<int> SelectedIndex => _selectedIndex;

        private readonly ReactiveProperty<int> _activeIndex;
        public ReadOnlyReactiveProperty<int> ActiveIndex => _activeIndex;

        public DeckEditModel Selected => _decks[_selectedIndex.Value];

        public bool IsSelectedActive => _selectedIndex.Value == _activeIndex.Value;

        public bool IsSaveValid => _decks[_activeIndex.Value].IsDeckValid;

        public DeckSetEditModel(
            IReadOnlyList<CardData> ownedCards,
            IReadOnlyList<IReadOnlyList<CardData>> decks,
            int activeIndex,
            int slotCount,
            int maxDeckSize)
        {
            for (int i = 0; i < slotCount; i++)
            {
                IReadOnlyList<CardData> deck = decks != null && i < decks.Count && decks[i] != null ? decks[i] : new CardData[0];
                var model = new DeckEditModel(ownedCards, deck, maxDeckSize);
                // デッキはこのモデルと同じだけ生きるので、購読は外さない
                model.Changed.Subscribe(_ => _deckChanged.OnNext(Unit.Default));
                _decks.Add(model);
            }

            int active = activeIndex >= 0 && activeIndex < slotCount ? activeIndex : 0;
            _activeIndex = new ReactiveProperty<int>(active);
            _initialActiveIndex = active;
            _selectedIndex = new ReactiveProperty<int>(active);
        }

        public DeckEditModel GetDeck(int index) => _decks[index];

        public void Select(int index)
        {
            if (index < 0 || index >= _decks.Count) return;
            _selectedIndex.Value = index;
        }

        // 個数は問わない（確かめるのは保存のとき）。既にアクティブなら false
        public bool TryActivateSelected()
        {
            if (IsSelectedActive) return false;
            _activeIndex.Value = _selectedIndex.Value;
            return true;
        }

        public CardData[][] CreateDecks()
        {
            var decks = new CardData[_decks.Count][];
            for (int i = 0; i < decks.Length; i++)
            {
                decks[i] = _decks[i].CreateDeck();
            }
            return decks;
        }
    }
}
