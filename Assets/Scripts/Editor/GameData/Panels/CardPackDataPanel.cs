using System.Collections.Generic;
using System.Linq;
using UnityEngine.UIElements;
using ToriStudio.MemoryRogue.Features.CardPacks;
using ToriStudio.MemoryRogue.Features.Cards;

namespace ToriStudio.MemoryRogue.Editor.GameData
{
    /// <summary>
    /// パックの名前と説明文、1個あたりの値段と枚数、出るカードとその確率を見せ、その id の名前と説明文を編集させる。
    /// 確率は CardPackOpener と同じ求め方: 重みでレアリティを選び（入っていないレアリティは除く）、その中から等しく選ぶ。
    /// </summary>
    internal sealed class CardPackDataPanel : GameDataPanelExtension<CardPackData>
    {
        public override IReadOnlyList<string> ReplacedProperties { get; } = new[] { "_cards" };

        protected override VisualElement CreatePanel(CardPackData pack, string locale)
        {
            var root = new VisualElement();
            root.Add(CreateProfile(pack, locale));
            root.Add(LocalizedTextEditor.Create(
                pack.Id,
                locale,
                new LocalizedTextEditor.Row("名前", CardPackTextHelper.NameTable),
                new LocalizedTextEditor.Row("説明", CardPackTextHelper.DescriptionTable, multiline: true)));
            root.Add(CreateOdds(pack, locale));
            return root;
        }

        protected override VisualElement CreateFieldEditor(CardPackData pack, string propertyPath, string locale)
        {
            return CardArrayEditor.Create(
                pack,
                propertyPath,
                "このチップ",
                locale,
                CardListParts.LibraryKind.Player,
                keepOrder: false);
        }

        private VisualElement CreateProfile(CardPackData pack, string locale)
        {
            var section = GameDataPanelElements.Section("画面での表示");
            var body = new VisualElement();
            body.style.flexDirection = FlexDirection.Row;
            if (pack.Illustration != null)
            {
                body.Add(GameDataPanelElements.Picture(pack.Illustration, 72f));
            }
            var texts = new VisualElement();
            texts.style.flexGrow = 1f;
            texts.style.flexShrink = 1f;
            texts.Add(GameDataPanelElements.Text(
                GameDataLocalizedText.Read(locale, CardPackTextHelper.NameTable, pack.Id),
                bold: true));
            texts.Add(GameDataPanelElements.Text(GameDataLocalizedText.Read(
                locale,
                CardPackTextHelper.DescriptionTable,
                pack.Id)));
            texts.Add(GameDataPanelElements.Text($"{pack.Price} TKN / {pack.CardCount}個入り（倍率は RunBalance）"));
            body.Add(texts);
            section.Add(body);
            return section;
        }

        private VisualElement CreateOdds(CardPackData pack, string locale)
        {
            Dictionary<CardRarity, List<CardData>> byRarity = pack.Cards
                .Where(card => card != null)
                .Distinct()
                .GroupBy(card => card.Rarity)
                .ToDictionary(group => group.Key, group => group.ToList());
            Dictionary<CardRarity, int> weights = pack.RarityWeights
                .Where(weight => weight != null && weight.Weight > 0 && byRarity.ContainsKey(weight.Rarity))
                .GroupBy(weight => weight.Rarity)
                .ToDictionary(group => group.Key, group => group.Sum(weight => weight.Weight));
            int total = weights.Values.Sum();

            var section = GameDataPanelElements.Section($"出るコマンド（{byRarity.Values.Sum(cards => cards.Count)}）");
            foreach (var (rarity, cards) in byRarity.OrderBy(pair => pair.Key))
            {
                int weight = weights.TryGetValue(rarity, out int value) ? value : 0;
                float rarityChance = total > 0 ? (float)weight / total : 0f;
                var header = GameDataPanelElements.Text($"{rarity}  {rarityChance:P1}（1個あたり {rarityChance / cards.Count:P2}）");
                header.style.unityFontStyleAndWeight = UnityEngine.FontStyle.Bold;
                header.style.marginTop = 4f;
                section.Add(header);
                if (weight == 0)
                {
                    section.Add(GameDataPanelElements.Text(new GameDataLocalizedText.Entry("重みが 0 なので出ません", true)));
                }
                string names = string.Join(
                    "、",
                    cards.Select(card => GameDataLocalizedText.Read(
                        locale,
                        CardTextHelper.NameTable,
                        card.Id).Text));
                section.Add(GameDataPanelElements.Text(names));
            }
            return section;
        }
    }
}
