using System.Collections.Generic;
using System.Linq;
using UnityEngine.UIElements;
using ToriStudio.MemoryRogue.Features.Cards;
using ToriStudio.MemoryRogue.Features.Units;

namespace ToriStudio.MemoryRogue.Editor.GameData
{
    /// <summary>
    /// 敵の、画面に出る名前と特徴、HP と行動回数、使うカード（説明文つき）を見せ、その id の名前と特徴を編集させる。
    /// カードの値を変えたときは、敵を選び直すと反映される。
    /// </summary>
    internal sealed class EnemyDataPanel : GameDataPanelExtension<EnemyData>
    {
        public override IReadOnlyList<string> ReplacedProperties { get; } = new[] { "_cards" };

        protected override VisualElement CreatePanel(EnemyData enemy, string locale)
        {
            var root = new VisualElement();
            root.Add(CreateProfile(enemy, locale));
            root.Add(LocalizedTextEditor.Create(
                enemy.Id,
                locale,
                new LocalizedTextEditor.Row("名前", EnemyTextHelper.NameTable),
                new LocalizedTextEditor.Row("特徴", EnemyTextHelper.DescriptionTable, multiline: true)));
            root.Add(CreateCards(enemy, locale));
            return root;
        }

        protected override VisualElement CreateFieldEditor(EnemyData enemy, string propertyPath, string locale)
        {
            return CardArrayEditor.Create(
                enemy,
                propertyPath,
                "この敵のコマンド",
                locale,
                CardListParts.LibraryKind.Enemy,
                keepOrder: true);
        }

        private VisualElement CreateProfile(EnemyData enemy, string locale)
        {
            var section = GameDataPanelElements.Section("画面での表示");
            var body = new VisualElement();
            body.style.flexDirection = FlexDirection.Row;
            if (enemy.Portrait != null)
            {
                body.Add(GameDataPanelElements.Picture(enemy.Portrait, 72f));
            }

            var texts = new VisualElement();
            texts.style.flexGrow = 1f;
            texts.style.flexShrink = 1f;
            texts.Add(GameDataPanelElements.Text(
                GameDataLocalizedText.Read(locale, EnemyTextHelper.NameTable, enemy.Id),
                bold: true));
            texts.Add(GameDataPanelElements.Text(GameDataLocalizedText.Read(
                locale,
                EnemyTextHelper.DescriptionTable,
                enemy.Id)));
            string actions = enemy.MinActionCount == enemy.MaxActionCount
                ? $"{enemy.MinActionCount}回"
                : $"{enemy.MinActionCount}〜{enemy.MaxActionCount}回";
            texts.Add(GameDataPanelElements.Text($"HP {enemy.MaxHp} / 行動 {actions}"));
            body.Add(texts);
            section.Add(body);
            return section;
        }

        private VisualElement CreateCards(EnemyData enemy, string locale)
        {
            CardData[] cards = enemy.Cards.Where(card => card != null).Distinct().ToArray();
            var section = GameDataPanelElements.Section($"使うコマンド（{cards.Length}）");
            foreach (CardData card in cards)
            {
                var row = new VisualElement();
                row.style.flexDirection = FlexDirection.Row;
                row.style.marginBottom = 6f;
                if (card.Illustration != null)
                {
                    row.Add(GameDataPanelElements.Picture(card.Illustration, 40f));
                }
                var texts = new VisualElement();
                texts.style.flexGrow = 1f;
                texts.style.flexShrink = 1f;
                CardDataPanel.AddTexts(texts, card, locale);
                row.Add(texts);
                section.Add(row);
            }
            return section;
        }
    }
}
