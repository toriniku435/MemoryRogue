using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;
using ToriStudio.MemoryRogue.Features.Cards;
using ToriStudio.MemoryRogue.Features.Run;
using ToriStudio.MemoryRogue.Editor.GameData;
using ToriStudio.MemoryRogue.TitleScene.ScriptableObjects;

namespace ToriStudio.MemoryRogue.Editor.BattleSimulation
{
    /// <summary>
    /// シミュレータのデッキ欄。左がデッキ（＋－で枚数）、右がコマンド一覧（ドラッグ・ダブルクリックで1枚足す）、下が最後に押したコマンドの説明。
    /// 並びと枚数は渡された List をそのまま書き換える。途中の枚数は問わず、本編で使えるデッキかどうかは実行する側が確かめる。
    /// </summary>
    internal sealed class BattleSimulatorDeckField : VisualElement
    {
        private const string Locale = "ja";
        private const float ListHeight = 300f;
        // 押すたびに下の欄がずれないよう、空でも取っておく
        private const float DetailHeight = 84f;
        // 全コマンドから組むときは、どの1種類でもデッキを埋められるだけ持っているとする
        private const int CopiesOfAllCards = DeckRule.MaxDeckSize;

        private readonly List<CardData> _deck;
        private readonly BattleSimulatorAutoDeckInput _autoDeck;
        private readonly Label _header = new();
        private readonly Label _autoDeckSource = new();
        private readonly Label _styleNote = new();
        private readonly Button _rebuildButton;
        private readonly IntegerField _attackCount = new("攻撃");
        private readonly IntegerField _defenseCount = new("防御");
        private readonly IntegerField _supportCount = new("補助");
        private readonly ScrollView _rows = new(ScrollViewMode.Vertical);
        private readonly VisualElement _detail = new();
        private readonly Func<RunBalance> _getBalance;

        public event Action OnChanged;

        public BattleSimulatorDeckField(
            List<CardData> deck,
            BattleSimulatorAutoDeckInput autoDeck,
            Func<RunBalance> getBalance)
        {
            _deck = deck;
            _autoDeck = autoDeck;
            _getBalance = getBalance;
            _rebuildButton = new Button(RebuildAutoDeck) { text = "組み直す" };
            if (_autoDeck.Rule.DeckSize == 0)
            {
                ResetAutoDeckCounts();
            }
            Add(CreateAutoDeckRow());

            var columns = new VisualElement();
            columns.style.flexDirection = FlexDirection.Row;
            columns.Add(CreateDeckColumn());
            columns.Add(CardListParts.CreateLibraryColumn(
                CardListParts.LibraryKind.Player,
                Locale,
                exclude: () => Array.Empty<CardData>(),
                onDrop: _ => { },
                onChoose: Add,
                onSelect: ShowDetail));
            Add(columns);
            _detail.style.minHeight = DetailHeight;
            _detail.Add(GameDataPanelElements.Text("コマンドを押すと、ここに説明が出ます"));
            Add(_detail);
            Refresh();
        }

        private VisualElement CreateDeckColumn()
        {
            var column = new VisualElement();
            column.style.flexGrow = 1f;
            column.style.flexBasis = 0f;
            column.style.marginRight = 6f;
            _header.style.unityFontStyleAndWeight = FontStyle.Bold;
            column.Add(_header);

            var buttons = new VisualElement();
            buttons.style.flexDirection = FlexDirection.Row;
            buttons.style.flexWrap = Wrap.Wrap;
            var firstBuild = new Button(DrawFirstBuild) { text = "ファーストビルドを引く" };
            firstBuild.tooltip = "ストーリーの始まりと同じ抽選でカードを引き、選んだ癖のおまかせで組んだデッキに入れ替える（押すたびに変わる）";
            buttons.Add(firstBuild);
            var allCards = new Button(BuildFromAllCards) { text = "全コマンドから組む" };
            allCards.tooltip = "プレイヤーが手に入れられるコマンドすべてを好きなだけ持っているとして、選んだ癖のおまかせで組んだデッキに入れ替える";
            buttons.Add(allCards);
            buttons.Add(new Button(Clear) { text = "空にする" });
            column.Add(buttons);

            _rows.style.height = ListHeight;
            CardListParts.Frame(_rows);
            CardListParts.RegisterDropTarget(_rows, Add);
            column.Add(_rows);
            return column;
        }

        private VisualElement CreateAutoDeckRow()
        {
            var box = new VisualElement();
            box.style.marginBottom = 6f;
            box.Add(SimulatorElements.DeckStyleField(_autoDeck.Style, ChangeStyle));
            _styleNote.style.whiteSpace = WhiteSpace.Normal;
            _styleNote.style.opacity = 0.7f;
            box.Add(_styleNote);
            var row = new VisualElement();
            row.style.flexDirection = FlexDirection.Row;
            row.style.alignItems = Align.Center;
            var title = new Label("おまかせの枠");
            title.style.unityFontStyleAndWeight = FontStyle.Bold;
            title.tooltip = "役割ごとに何枚入れるか。ここで変えても、本編（RunBalance）にも癖のアセットにも効かない";
            row.Add(title);
            foreach (var field in new[] { _attackCount, _defenseCount, _supportCount })
            {
                field.isDelayed = true;
                field.labelElement.style.minWidth = 0f;
                field.style.width = 76f;
                field.style.marginLeft = 8f;
                field.RegisterValueChangedCallback(_ => ApplyAutoDeckCounts());
                row.Add(field);
            }
            _rebuildButton.tooltip = "同じコマンドのまま、この癖と枠でデッキを組み直す";
            row.Add(_rebuildButton);
            row.Add(new Button(ResetAutoDeckCounts) { text = "枠を戻す", tooltip = "選んだ癖の、もとの枠に戻す" });
            box.Add(row);
            _autoDeckSource.style.opacity = 0.7f;
            box.Add(_autoDeckSource);
            RefreshAutoDeckRow();
            return box;
        }

        private void ApplyAutoDeckCounts()
        {
            _autoDeck.SetCounts(
                Mathf.Max(0, _attackCount.value),
                Mathf.Max(0, _defenseCount.value),
                Mathf.Max(0, _supportCount.value));
            RefreshAutoDeckRow();
        }

        // 手で直したデッキは勝手に消さず、「組み直す」を待つ
        private void ChangeStyle(AutoDeckStyleData style)
        {
            bool isUntouched = _deck.Count == 0 || _deck.SequenceEqual(_autoDeck.Build());
            _autoDeck.SetStyle(style);
            ResetAutoDeckCounts();
            if (isUntouched && _autoDeck.OwnedCount > 0)
            {
                RebuildAutoDeck();
            }
        }

        private void ResetAutoDeckCounts()
        {
            var style = _autoDeck.Style;
            var balance = _getBalance.Invoke();
            if (style == null && balance == null) return;

            var rule = style != null ? style.CreateRule() : balance.CreateAutoDeckRule();
            _autoDeck.SetCounts(rule.AttackCount, rule.DefenseCount, rule.SupportCount);
            RefreshAutoDeckRow();
        }

        private void RebuildAutoDeck()
        {
            _deck.Clear();
            _deck.AddRange(_autoDeck.Build());
            NotifyChanged();
        }

        private void RefreshAutoDeckRow()
        {
            _styleNote.text = _autoDeck.Style != null ? _autoDeck.Style.Note : "レアリティが高い順、同じならコストが低い順に枠を埋める";
            var rule = _autoDeck.Rule;
            _attackCount.SetValueWithoutNotify(rule.AttackCount);
            _defenseCount.SetValueWithoutNotify(rule.DefenseCount);
            _supportCount.SetValueWithoutNotify(rule.SupportCount);
            bool hasOwned = _autoDeck.OwnedCount > 0;
            _rebuildButton.SetEnabled(hasOwned && rule.DeckSize > 0);
            _autoDeckSource.text = hasOwned
                ? $"元にするコマンド: {_autoDeck.OwnedName} {_autoDeck.OwnedCount}個から {rule.DeckSize}枚"
                : "ファーストビルドを引くか、全コマンドから組むと、そこから組み直せます";
        }

        private void Add(CardData card)
        {
            _deck.Add(card);
            NotifyChanged();
        }

        private void Remove(CardData card)
        {
            _deck.Remove(card);
            NotifyChanged();
        }

        private new void Clear()
        {
            _deck.Clear();
            NotifyChanged();
        }

        private void DrawFirstBuild()
        {
            var balance = _getBalance.Invoke();
            if (balance == null) return;

            var owned = balance.StartOwnedCards.Concat(balance.OpenFirstBuild(new System.Random())).ToArray();
            _autoDeck.SetOwned("ファーストビルドで引いた", owned);
            RefreshAutoDeckRow();
            RebuildAutoDeck();
        }

        // 「すべて」の中身は、図鑑（コマンドコレクション）に並ぶものと同じ
        private void BuildFromAllCards()
        {
            var collection = AssetDatabase.FindAssets("t:" + nameof(CardCollectionData))
                .Select(guid => AssetDatabase.LoadAssetAtPath<CardCollectionData>(AssetDatabase.GUIDToAssetPath(guid)))
                .FirstOrDefault();
            var balance = _getBalance.Invoke();
            if (collection == null || balance == null) return;

            _autoDeck.SetOwned(
                $"全コマンド{CopiesOfAllCards}枚ずつ、計",
                collection.CreateAllCards(balance.ShopPacks).SelectMany(card => Enumerable.Repeat(card, CopiesOfAllCards)));
            RefreshAutoDeckRow();
            RebuildAutoDeck();
        }

        // 一覧の選択が外れただけなら null が来るので、前の説明を残す
        private void ShowDetail(CardData card)
        {
            if (card == null) return;
            _detail.Clear();
            _detail.Add(CardListParts.CreateDetail(card, Locale));
        }

        private void NotifyChanged()
        {
            Refresh();
            OnChanged?.Invoke();
        }

        private void Refresh()
        {
            // 消したアセットを指したまま開き直すことがある
            _deck.RemoveAll(card => card == null);
            _header.text = $"デッキ（{_deck.Count} / {DeckRule.MaxDeckSize}）";
            _rows.Clear();
            var groups = _deck.GroupBy(card => card)
                .OrderBy(group => AutoDeckBuilder.RoleOf(group.Key))
                .ThenBy(group => group.Key.Rarity)
                .ThenBy(group => CardListParts.NameOf(group.Key, Locale))
                .ToList();
            foreach (var group in groups)
            {
                _rows.Add(CreateRow(group.Key, group.Count()));
            }
        }

        private VisualElement CreateRow(CardData card, int count)
        {
            var row = CardListParts.MakeRow();
            CardListParts.BindRow(row, card, Locale);
            row.RegisterCallback<ClickEvent>(_ => ShowDetail(card));
            row.Add(new Button(() => Remove(card)) { text = "－" });
            var number = new Label(count.ToString());
            number.style.width = 20f;
            number.style.unityTextAlign = TextAnchor.MiddleCenter;
            row.Add(number);
            row.Add(new Button(() => Add(card)) { text = "＋" });
            return row;
        }
    }
}
