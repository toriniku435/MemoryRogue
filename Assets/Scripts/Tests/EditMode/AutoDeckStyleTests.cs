using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEditor;
using ToriStudio.MemoryRogue.Features.Cards;
using ToriStudio.MemoryRogue.Features.Run;
using ToriStudio.MemoryRogue.TitleScene.ScriptableObjects;

namespace ToriStudio.MemoryRogue.Tests.EditMode
{
    /// <summary>
    /// おまかせの癖のアセットが、そのまま戦えるデッキを組めること。
    /// </summary>
    public sealed class AutoDeckStyleTests
    {
        private static IEnumerable<AutoDeckStyleData> Styles => LoadAll<AutoDeckStyleData>();

        [Test]
        public void Style_BuildsAFullDeck_FromAllCards([ValueSource(nameof(Styles))] AutoDeckStyleData style)
        {
            var all = LoadAll<CardCollectionData>().First().CreateAllCards(LoadAll<RunBalance>().First().ShopPacks);
            var owned = all.SelectMany(card => Enumerable.Repeat(card, DeckRule.MaxDeckSize)).ToList();
            var rule = style.CreateRule();

            var deck = AutoDeckBuilder.Build(owned, rule);

            Assert.AreEqual(DeckRule.MaxDeckSize, deck.Length);
            foreach (var core in rule.CoreCards.GroupBy(card => card))
            {
                Assert.GreaterOrEqual(
                    deck.Count(card => card == core.Key),
                    core.Count(),
                    $"{core.Key.name} が入りきらない（手に入らないカードか、上限を超えた指定）");
            }
        }

        private static List<T> LoadAll<T>() where T : UnityEngine.Object
        {
            return AssetDatabase.FindAssets("t:" + typeof(T).Name)
                .Select(guid => AssetDatabase.LoadAssetAtPath<T>(AssetDatabase.GUIDToAssetPath(guid)))
                .ToList();
        }
    }
}
