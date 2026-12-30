using UnityEngine.UIElements;
using ToriStudio.MemoryRogue.Features.Cards;

namespace ToriStudio.MemoryRogue.Editor.GameData
{
    /// <summary>
    /// カードの、画面に出る名前と説明文（効果の数値を差し込んだもの）を見せ、その id の名前と説明文を編集させる。
    /// 説明文は Smart String（数値を {名前} で差し込む）として書き込む。
    /// </summary>
    internal sealed class CardDataPanel : GameDataPanelExtension<CardData>
    {
        protected override VisualElement CreatePanel(CardData card, string locale)
        {
            var section = GameDataPanelElements.Section("画面での表示");
            var body = new VisualElement();
            body.style.flexDirection = FlexDirection.Row;
            if (card.Illustration != null)
            {
                body.Add(GameDataPanelElements.Picture(card.Illustration, 72f));
            }

            var texts = new VisualElement();
            texts.style.flexGrow = 1f;
            texts.style.flexShrink = 1f;
            AddTexts(texts, card, locale);
            texts.Add(GameDataPanelElements.Text(Summary(card)));
            body.Add(texts);
            section.Add(body);

            var root = new VisualElement();
            root.Add(section);
            root.Add(LocalizedTextEditor.Create(
                card.Id,
                locale,
                new LocalizedTextEditor.Row("名前", CardTextHelper.NameTable),
                new LocalizedTextEditor.Row(
                    "説明",
                    CardTextHelper.DescriptionTable,
                    multiline: true,
                    smart: true,
                    values: card.CreateDescriptionValues)));
            return root;
        }

        internal static void AddTexts(VisualElement parent, CardData card, string locale)
        {
            parent.Add(GameDataPanelElements.Text(
                GameDataLocalizedText.Read(locale, CardTextHelper.NameTable, card.Id),
                bold: true));
            parent.Add(GameDataPanelElements.Text(GameDataLocalizedText.Read(
                locale,
                CardTextHelper.DescriptionTable,
                card.Id,
                card.CreateDescriptionValues())));
        }

        private string Summary(CardData card)
        {
            string summary = $"コスト {card.Cost} / {card.Rarity} / 対象: {(card.TargetsOpponent ? "敵" : "自分")}";
            if (card.TokenCost > 0)
            {
                summary += $" / トークン {card.TokenCost}";
            }
            if (card.MaxCopiesInDeck > 0)
            {
                summary += $" / デッキに{card.MaxCopiesInDeck}個まで";
            }
            return summary;
        }
    }
}
