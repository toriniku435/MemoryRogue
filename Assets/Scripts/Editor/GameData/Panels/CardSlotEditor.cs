using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;
using ToriStudio.MemoryRogue.Features.Cards;

namespace ToriStudio.MemoryRogue.Editor.GameData
{
    /// <summary>
    /// カード1つの欄（ステージの勝利報酬）を、一覧からのドラッグかダブルクリックで差し替える。「外す」で空にする。
    /// </summary>
    internal sealed class CardSlotEditor
    {
        private readonly ScriptableObject _asset;
        private readonly string _propertyName;
        private readonly string _locale;
        private readonly VisualElement _detail = new();

        private CardSlotEditor(ScriptableObject asset, string propertyName, string locale)
        {
            _asset = asset;
            _propertyName = propertyName;
            _locale = locale;
        }

        public static VisualElement Create(ScriptableObject asset, string propertyName, string title, string locale)
        {
            return new CardSlotEditor(asset, propertyName, locale).Build(title);
        }

        private VisualElement Build(string title)
        {
            CardListParts.BeginEditing(_asset);
            var current = new SerializedObject(_asset).FindProperty(_propertyName).objectReferenceValue as CardData;
            var section = new VisualElement();
            section.Add(CardArrayEditor.Hint("一覧からドラッグ・ダブルクリックで差し替え。Project からもドロップできる"));
            var columns = new VisualElement();
            columns.style.flexDirection = FlexDirection.Row;

            var slotColumn = new VisualElement();
            slotColumn.style.flexGrow = 1f;
            slotColumn.style.flexBasis = 0f;
            slotColumn.style.marginRight = 6f;
            var header = new Label(title);
            header.style.unityFontStyleAndWeight = FontStyle.Bold;
            slotColumn.Add(header);
            var slot = CardListParts.MakeRow();
            CardListParts.BindRow(slot, current, _locale);
            slot.style.height = 32f;
            CardListParts.Frame(slot);
            slot.RegisterCallback<PointerDownEvent>(_ => ShowDetail(current));
            CardListParts.RegisterDropTarget(slot, Set);
            slotColumn.Add(slot);
            var clear = new Button(() => Set(null)) { text = "外す" };
            clear.SetEnabled(current != null);
            clear.style.alignSelf = Align.FlexStart;
            slotColumn.Add(clear);
            columns.Add(slotColumn);

            columns.Add(CardListParts.CreateLibraryColumn(CardListParts.LibraryKind.Player, _locale,
                () => current != null ? new[] { current } : new CardData[0], _ => { }, Set, ShowDetail));
            section.Add(columns);
            section.Add(_detail);
            ShowDetail(CardListParts.Selected ?? current);
            return section;
        }

        private void ShowDetail(CardData card)
        {
            CardListParts.Selected = card;
            _detail.Clear();
            _detail.Add(CardListParts.CreateDetail(card, _locale));
        }

        private void Set(CardData card)
        {
            CardListParts.Selected = card;
            var serialized = new SerializedObject(_asset);
            serialized.FindProperty(_propertyName).objectReferenceValue = card;
            serialized.ApplyModifiedProperties();
        }
    }
}
