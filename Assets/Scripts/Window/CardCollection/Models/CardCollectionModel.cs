using System.Collections.Generic;
using R3;
using ToriStudio.MemoryRogue.Features.Cards;

namespace ToriStudio.MemoryRogue.Window.CardCollection.Models
{
    /// <summary>コマンドコレクションのリストの1行: カードと、一度でも手に入れたことがあるか。</summary>
    public readonly struct CardCollectionEntry
    {
        public CardData Card { get; }
        public bool IsDiscovered { get; }

        public CardCollectionEntry(CardData card, bool isDiscovered)
        {
            Card = card;
            IsDiscovered = isDiscovered;
        }
    }

    /// <summary>
    /// コマンドコレクションの中身。絞り込み（0 が「すべて」、1 からがパックごと）と、今リストに並べる行を持つ。
    /// 手に入れたことがあるかは ID の集合で受け取るので、セーブのことは知らない。
    /// </summary>
    public sealed class CardCollectionModel
    {
        private readonly IReadOnlyList<CardData> _all;
        private readonly IReadOnlyList<IReadOnlyList<CardData>> _filters;
        private readonly ISet<string> _discoveredIds;
        private readonly List<CardCollectionEntry> _entries = new List<CardCollectionEntry>();

        private readonly Subject<Unit> _changed = new Subject<Unit>();
        public Observable<Unit> Changed => _changed;

        public int FilterCount => _filters.Count;

        public int SelectedFilter { get; private set; }

        public IReadOnlyList<CardCollectionEntry> Entries => _entries;

        // 「すべて」のうちの数
        public int DiscoveredCount
        {
            get
            {
                int count = 0;
                foreach (var card in _all)
                {
                    if (IsDiscovered(card))
                    {
                        count++;
                    }
                }
                return count;
            }
        }

        public int TotalCount => _all.Count;

        public CardCollectionModel(
            IReadOnlyList<CardData> all,
            IReadOnlyList<IReadOnlyList<CardData>> packFilters,
            ISet<string> discoveredIds)
        {
            _all = all ?? new CardData[0];
            var filters = new List<IReadOnlyList<CardData>> { _all };
            if (packFilters != null)
            {
                filters.AddRange(packFilters);
            }
            _filters = filters;
            _discoveredIds = discoveredIds ?? new HashSet<string>();
            Build();
        }

        public bool IsDiscovered(CardData card)
        {
            return card != null && _discoveredIds.Contains(card.Id);
        }

        public void SelectFilter(int index)
        {
            if (index < 0 || index >= _filters.Count || index == SelectedFilter) return;
            SelectedFilter = index;
            Build();
            _changed.OnNext(Unit.Default);
        }

        private void Build()
        {
            _entries.Clear();
            foreach (var card in _filters[SelectedFilter])
            {
                if (card != null)
                {
                    _entries.Add(new CardCollectionEntry(card, IsDiscovered(card)));
                }
            }
        }
    }
}
