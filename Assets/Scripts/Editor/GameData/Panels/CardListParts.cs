using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.UIElements;
using ToriStudio.MemoryRogue.Features.CardPacks;
using ToriStudio.MemoryRogue.Features.Cards;
using ToriStudio.MemoryRogue.Features.Run;
using ToriStudio.MemoryRogue.Features.Units;

namespace ToriStudio.MemoryRogue.Editor.GameData
{
    /// <summary>
    /// カードを選ぶ編集（パックの中身・敵のカード・ステージの報酬）が共有する部品: カード一覧、行、ドラッグ、詳細。
    /// ドラッグはエディタの DragAndDrop なので、Project ウインドウのカードもそのまま落とせる。
    /// </summary>
    internal static class CardListParts
    {
        /// <summary>
        /// カード一覧の種類。プレイヤー向け（パック・ステージ報酬）か、敵向けか。
        /// </summary>
        public enum LibraryKind
        {
            Player,
            Enemy,
        }

        private const float RowHeight = 24f;
        private const float DragThreshold = 6f;

        private static readonly Color DropHighlight = new(0.3f, 0.8f, 1f, 0.25f);

        // パネルは値が変わるたびに作り直されるので、検索・選択・表示の切り替えはここで作り直しを越える
        private static readonly Dictionary<LibraryKind, bool> ShowAll = new();
        private static string _search = string.Empty;
        private static ScriptableObject _selectedOwner;

        public static CardData Selected { get; set; }

        // 選択は同じアセットを編集している間だけ持ち越す（別のアセットに移ったら空から）
        public static void BeginEditing(ScriptableObject asset)
        {
            if (_selectedOwner == asset) return;
            _selectedOwner = asset;
            Selected = null;
        }

        public static string NameOf(CardData card, string locale)
        {
            return GameDataLocalizedText.Read(locale, CardTextHelper.NameTable, card.Id).Text;
        }

        public static Color RarityColor(CardRarity rarity)
        {
            return rarity switch
            {
                CardRarity.Rare => new Color(1f, 0.45f, 0.85f),
                CardRarity.Epic => new Color(1f, 0.82f, 0.3f),
                _ => new Color(0.45f, 0.9f, 1f),
            };
        }

        // 一覧の列。exclude に入っているものは出さない（もう入っているもの）。検索と表示の切り替えは一覧だけを入れ替える
        public static VisualElement CreateLibraryColumn(
            LibraryKind kind,
            string locale,
            Func<IReadOnlyCollection<CardData>> exclude,
            Action<CardData> onDrop,
            Action<CardData> onChoose,
            Action<CardData> onSelect)
        {
            var items = new List<CardData>();
            var header = new Label();
            ListView list = null;

            void Refresh()
            {
                IReadOnlyCollection<CardData> excluded = exclude.Invoke();
                items.Clear();
                items.AddRange(LoadLibrary(kind, locale).Where(card => !excluded.Contains(card)));
                header.text = $"コマンド一覧（{items.Count}）";
                list.Rebuild();
                int index = items.IndexOf(Selected);
                if (index >= 0)
                {
                    list.SetSelectionWithoutNotify(new[] { index });
                }
                else
                {
                    list.ClearSelection();
                }
            }

            var filters = new VisualElement();
            var search = new ToolbarSearchField();
            search.style.width = StyleKeyword.Auto;
            search.SetValueWithoutNotify(_search);
            search.RegisterValueChangedCallback(change =>
            {
                _search = change.newValue;
                Refresh();
            });
            filters.Add(search);
            string toggleLabel = kind == LibraryKind.Player ? "敵が使うコマンドも出す" : "プレイヤーのコマンドも出す";
            var toggle = new Toggle(toggleLabel) { value = ShowAll.TryGetValue(kind, out bool showAll) && showAll };
            toggle.RegisterValueChangedCallback(change =>
            {
                ShowAll[kind] = change.newValue;
                Refresh();
            });
            filters.Add(toggle);

            var column = CreateColumn(header, filters, items, locale, onDrop, onChoose, onSelect, out list);
            Refresh();
            return column;
        }

        public static VisualElement CreateColumn(
            Label header,
            VisualElement filters,
            List<CardData> cards,
            string locale,
            Action<CardData> onDrop,
            Action<CardData> onChoose,
            Action<CardData> onSelect,
            out ListView list)
        {
            var column = new VisualElement();
            column.style.flexGrow = 1f;
            column.style.flexBasis = 0f;
            column.style.marginRight = 6f;
            header.style.unityFontStyleAndWeight = FontStyle.Bold;
            column.Add(header);
            if (filters != null)
            {
                column.Add(filters);
            }

            var view = new ListView(
                cards,
                RowHeight,
                MakeRow,
                (element, index) => BindRow(element, cards[index], locale))
            {
                selectionType = SelectionType.Single,
            };
            view.style.height = 280f;
            Frame(view);
            view.selectionChanged += _ => onSelect.Invoke(view.selectedItem as CardData);
            view.itemsChosen += chosen =>
            {
                if (chosen.FirstOrDefault() is CardData card)
                {
                    onChoose.Invoke(card);
                }
            };
            int selectedIndex = cards.IndexOf(Selected);
            if (selectedIndex >= 0)
            {
                view.SetSelectionWithoutNotify(new[] { selectedIndex });
                view.ScrollToItem(selectedIndex);
            }
            RegisterDropTarget(view, onDrop);
            column.Add(view);
            list = view;
            return column;
        }

        public static VisualElement MakeRow()
        {
            var row = new VisualElement();
            row.style.flexDirection = FlexDirection.Row;
            row.style.alignItems = Align.Center;
            row.style.paddingLeft = 4f;
            var icon = new Image { name = "icon", scaleMode = ScaleMode.ScaleToFit };
            icon.style.width = 20f;
            icon.style.height = 20f;
            icon.style.marginRight = 6f;
            var name = new Label { name = "name" };
            name.style.flexGrow = 1f;
            var rarity = new Label { name = "rarity" };
            rarity.style.paddingRight = 6f;
            row.Add(icon);
            row.Add(name);
            row.Add(rarity);
            RegisterDragSource(row);
            return row;
        }

        public static void BindRow(VisualElement row, CardData card, string locale)
        {
            row.userData = card;
            row.Q<Image>("icon").sprite = card != null ? card.Illustration : null;
            row.Q<Label>("name").text = card != null ? NameOf(card, locale) : "（なし）";
            var rarity = row.Q<Label>("rarity");
            rarity.text = card != null ? $"{card.Rarity}  {card.Cost}" : string.Empty;
            rarity.style.color = card != null ? RarityColor(card.Rarity) : Color.white;
        }

        public static void Frame(VisualElement element)
        {
            element.style.borderTopWidth = element.style.borderBottomWidth = element.style.borderLeftWidth = element.style.borderRightWidth = 1f;
            element.style.borderTopColor = element.style.borderBottomColor = element.style.borderLeftColor = element.style.borderRightColor =
                new Color(0f, 0f, 0f, 0.35f);
        }

        // 行を少し動かしたら、エディタのドラッグ（Project からのドロップと同じ仕組み）を始める
        public static void RegisterDragSource(VisualElement row)
        {
            Vector2? pressedAt = null;
            row.RegisterCallback<PointerDownEvent>(down =>
            {
                if (down.button == 0)
                {
                    pressedAt = down.position;
                }
            });
            row.RegisterCallback<PointerUpEvent>(_ => pressedAt = null);
            row.RegisterCallback<PointerMoveEvent>(move =>
            {
                if (pressedAt == null || row.userData is not CardData card) return;
                if (((Vector2)move.position - pressedAt.Value).sqrMagnitude < DragThreshold * DragThreshold) return;
                pressedAt = null;
                DragAndDrop.PrepareStartDrag();
                DragAndDrop.objectReferences = new UnityEngine.Object[] { card };
                DragAndDrop.StartDrag(card.name);
            });
        }

        public static void RegisterDropTarget(VisualElement target, Action<CardData> onDrop)
        {
            target.RegisterCallback<DragUpdatedEvent>(_ =>
            {
                DragAndDrop.visualMode = DraggedCards().Any() ? DragAndDropVisualMode.Copy : DragAndDropVisualMode.Rejected;
                target.style.backgroundColor = DragAndDrop.visualMode == DragAndDropVisualMode.Copy ? DropHighlight : StyleKeyword.Null;
            });
            target.RegisterCallback<DragLeaveEvent>(_ => target.style.backgroundColor = StyleKeyword.Null);
            target.RegisterCallback<DragExitedEvent>(_ => target.style.backgroundColor = StyleKeyword.Null);
            target.RegisterCallback<DragPerformEvent>(_ =>
            {
                DragAndDrop.AcceptDrag();
                target.style.backgroundColor = StyleKeyword.Null;
                foreach (CardData card in DraggedCards().ToList())
                {
                    onDrop.Invoke(card);
                }
            });
        }

        public static VisualElement CreateDetail(CardData card, string locale)
        {
            var box = new VisualElement();
            box.style.marginTop = 6f;
            if (card == null) return box;
            box.style.flexDirection = FlexDirection.Row;
            if (card.Illustration != null)
            {
                box.Add(GameDataPanelElements.Picture(card.Illustration, 64f));
            }
            var texts = new VisualElement();
            texts.style.flexGrow = 1f;
            texts.style.flexShrink = 1f;
            CardDataPanel.AddTexts(texts, card, locale);
            var info = GameDataPanelElements.Text($"{card.Rarity} / コスト {card.Cost} / {card.name}");
            info.style.color = RarityColor(card.Rarity);
            texts.Add(info);
            box.Add(texts);
            return box;
        }

        private static IEnumerable<CardData> DraggedCards()
        {
            return DragAndDrop.objectReferences.OfType<CardData>();
        }

        // プレイヤー向けはパックとステージ報酬に入っているもの、敵向けは敵かほかのカード（割り込みなど）が参照しているもの。どちらにも無い新しいカードは両方に出す
        private static List<CardData> LoadLibrary(LibraryKind kind, string locale)
        {
            List<CardData> all = LoadAll<CardData>();
            if (!(ShowAll.TryGetValue(kind, out bool showAll) && showAll))
            {
                var playerCards = new HashSet<CardData>(LoadAll<CardPackData>().SelectMany(pack => pack.Cards));
                playerCards.UnionWith(LoadAll<StageData>().Select(stage => stage.CreateReward(true).Card));
                // 敵のカードはカードの欄のほか、選び方の設定（Spec の表）からも参照されるので、依存から集める
                var enemyCards = new HashSet<CardData>(LoadAll<EnemyData>().SelectMany(FindReferencedCards));
                enemyCards.UnionWith(all.SelectMany(FindReferencedCards));
                all = kind == LibraryKind.Player
                    ? all.Where(card => playerCards.Contains(card) || !enemyCards.Contains(card)).ToList()
                    : all.Where(card => enemyCards.Contains(card) || !playerCards.Contains(card)).ToList();
            }
            if (!string.IsNullOrWhiteSpace(_search))
            {
                string query = _search.Trim();
                all = all.Where(card => NameOf(card, locale).IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0
                    || card.name.IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0).ToList();
            }
            return all.OrderBy(card => card.Rarity).ThenBy(card => NameOf(card, locale)).ToList();
        }

        private static IEnumerable<CardData> FindReferencedCards(ScriptableObject asset)
        {
            return AssetDatabase.GetDependencies(AssetDatabase.GetAssetPath(asset), false)
                .Select(AssetDatabase.LoadAssetAtPath<CardData>)
                .Where(card => card != null && card != asset);
        }

        private static List<T> LoadAll<T>() where T : ScriptableObject
        {
            return AssetDatabase.FindAssets("t:" + typeof(T).Name)
                .Select(guid => AssetDatabase.LoadAssetAtPath<T>(AssetDatabase.GUIDToAssetPath(guid)))
                .Where(asset => asset != null)
                .ToList();
        }
    }
}
