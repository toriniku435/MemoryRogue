using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;
using ToriStudio.MemoryRogue.Features.Cards;

namespace ToriStudio.MemoryRogue.Editor.GameData
{
    /// <summary>
    /// カードの配列（パックの中身・敵のカード）を、デッキ編集のように2つの一覧の間のドラッグで出し入れする。ダブルクリックでも移る。
    /// 重複は入れない。keepOrder なら並びをアセットのまま見せる（決まった順で使う敵があるため。並べ替えは Inspector で）。
    /// </summary>
    internal sealed class CardArrayEditor
    {
        private readonly ScriptableObject _asset;
        private readonly string _propertyName;
        private readonly string _locale;
        private readonly VisualElement _detail = new();

        private CardArrayEditor(ScriptableObject asset, string propertyName, string locale)
        {
            _asset = asset;
            _propertyName = propertyName;
            _locale = locale;
        }

        public static VisualElement Create(
            ScriptableObject asset,
            string propertyName,
            string title,
            string locale,
            CardListParts.LibraryKind kind,
            bool keepOrder)
        {
            return new CardArrayEditor(asset, propertyName, locale).Build(title, kind, keepOrder);
        }

        internal static Label Hint(string text)
        {
            var hint = new Label(text);
            hint.style.opacity = 0.6f;
            hint.style.marginBottom = 4f;
            return hint;
        }

        private VisualElement Build(string title, CardListParts.LibraryKind kind, bool keepOrder)
        {
            CardListParts.BeginEditing(_asset);
            List<CardData> current = ReadCards().Distinct().ToList();
            if (!keepOrder)
            {
                current = current.OrderBy(card => card.Rarity).ThenBy(card => CardListParts.NameOf(
                    card,
                    _locale)).ToList();
            }

            var section = new VisualElement();
            section.Add(Hint("ドラッグ・ダブルクリックで出し入れ。Project からもドロップできる"));
            var columns = new VisualElement();
            columns.style.flexDirection = FlexDirection.Row;
            columns.Add(CardListParts.CreateColumn(
                new Label($"{title}（{current.Count}）"),
                null,
                current,
                _locale,
                Add,
                Remove,
                ShowDetail,
                out _));
            columns.Add(CardListParts.CreateLibraryColumn(kind, _locale, () => current, Remove, Add, ShowDetail));
            section.Add(columns);
            section.Add(_detail);
            ShowDetail(CardListParts.Selected);
            return section;
        }

        private IEnumerable<CardData> ReadCards()
        {
            SerializedProperty cards = new SerializedObject(_asset).FindProperty(_propertyName);
            for (int i = 0; i < cards.arraySize; i++)
            {
                if (cards.GetArrayElementAtIndex(i).objectReferenceValue is CardData card)
                {
                    yield return card;
                }
            }
        }

        private void ShowDetail(CardData card)
        {
            CardListParts.Selected = card;
            _detail.Clear();
            _detail.Add(CardListParts.CreateDetail(card, _locale));
        }

        private void Add(CardData card)
        {
            CardListParts.Selected = card;
            var serialized = new SerializedObject(_asset);
            SerializedProperty cards = serialized.FindProperty(_propertyName);
            for (int i = 0; i < cards.arraySize; i++)
            {
                if (cards.GetArrayElementAtIndex(i).objectReferenceValue == card) return;
            }
            cards.arraySize++;
            cards.GetArrayElementAtIndex(cards.arraySize - 1).objectReferenceValue = card;
            serialized.ApplyModifiedProperties();
        }

        private void Remove(CardData card)
        {
            CardListParts.Selected = card;
            var serialized = new SerializedObject(_asset);
            SerializedProperty cards = serialized.FindProperty(_propertyName);
            for (int i = cards.arraySize - 1; i >= 0; i--)
            {
                if (cards.GetArrayElementAtIndex(i).objectReferenceValue != card) continue;
                // 参照の入った要素は DeleteArrayElementAtIndex だけだと null になって残るので、先に null にしてから消す
                cards.GetArrayElementAtIndex(i).objectReferenceValue = null;
                cards.DeleteArrayElementAtIndex(i);
            }
            serialized.ApplyModifiedProperties();
        }
    }
}
