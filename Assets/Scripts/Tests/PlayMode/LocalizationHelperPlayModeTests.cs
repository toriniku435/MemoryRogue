using System.Collections;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;
using UnityEngine.TestTools;
using ToriStudio.MemoryRogue.Features.Cards;
using ToriStudio.MemoryRogue.Foundation.Localization;
using ToriStudio.MemoryRogue.Foundation.Specs;

namespace ToriStudio.MemoryRogue.Tests.PlayMode
{
    /// <summary>
    /// LocalizationHelperの取得はLocalizationSettingsの初期化(Addressables経由)を必要とし、
    /// Edit Modeでは解決できないためここに置いている(EditMode/PlayModeの使い分けはCLAUDE.mdを参照)。
    /// テーブルのキーがCardData.Idそのものであることも、このテストが実質的な検証になっている。
    /// </summary>
    public sealed class LocalizationHelperPlayModeTests
    {
        private Locale _originalLocale;

        [UnitySetUp]
        public IEnumerator SetUp()
        {
            yield return LocalizationSettings.InitializationOperation;
            _originalLocale = LocalizationSettings.SelectedLocale;
        }

        [UnityTearDown]
        public IEnumerator TearDown()
        {
            // 選択ロケールはグローバル状態なので、他のテストに影響しないよう必ず戻す
            LocalizationSettings.SelectedLocale = _originalLocale;
            yield return null;
        }

        [UnityTest]
        public IEnumerator GetCardName_ReturnsEntryOfSelectedLocale()
        {
            var card = NewCard("Attack");

            LocalizationSettings.SelectedLocale = LocalizationSettings.AvailableLocales.GetLocale("ja");
            yield return null;
            Assert.AreEqual("アタック", CardTextHelper.GetName(card));

            LocalizationSettings.SelectedLocale = LocalizationSettings.AvailableLocales.GetLocale("en");
            yield return null;
            Assert.AreEqual("Attack", CardTextHelper.GetName(card));
        }

        // 説明文もカード名と同じくCardData.Idがキー(テーブルだけが違う)。数値は文章に書かれておらず、カードの効果から入る
        [UnityTest]
        public IEnumerator GetCardDescription_ReturnsEntryOfSelectedLocale()
        {
            var card = NewCard("Attack");
            SetField(card, "_effectSpecs", new[] { new Spec("BasicAttack", new[] { 6 }) });

            LocalizationSettings.SelectedLocale = LocalizationSettings.AvailableLocales.GetLocale("ja");
            yield return null;
            Assert.AreEqual("6ダメージを与える", CardTextHelper.GetDescription(card));

            LocalizationSettings.SelectedLocale = LocalizationSettings.AvailableLocales.GetLocale("en");
            yield return null;
            Assert.AreEqual("Deal 6 damage", CardTextHelper.GetDescription(card));
        }

        // UITextテーブルはキーがUiTextKeyのenum名。enumとテーブルの対応そのものはUiTextKeyTests(EditMode)で見ている
        [UnityTest]
        public IEnumerator GetUiText_ReturnsEntryOfSelectedLocale()
        {
            LocalizationSettings.SelectedLocale = LocalizationSettings.AvailableLocales.GetLocale("ja");
            yield return null;
            Assert.AreEqual("コマンドデッキ", LocalizationHelper.GetUiText(UiTextKey.DeckPile));
            Assert.AreEqual("アーカイブ", LocalizationHelper.GetUiText(UiTextKey.DiscardPile));

            LocalizationSettings.SelectedLocale = LocalizationSettings.AvailableLocales.GetLocale("en");
            yield return null;
            Assert.AreEqual("COMMAND DECK", LocalizationHelper.GetUiText(UiTextKey.DeckPile));
            Assert.AreEqual("ARCHIVE", LocalizationHelper.GetUiText(UiTextKey.DiscardPile));
        }

        private CardData NewCard(string id)
        {
            var card = ScriptableObject.CreateInstance<CardData>();
            SetField(card, "_id", id);
            return card;
        }

        private void SetField(CardData card, string name, object value)
        {
            typeof(CardData).GetField(name, BindingFlags.Instance | BindingFlags.NonPublic).SetValue(card, value);
        }
    }
}
