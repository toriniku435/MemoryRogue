using System;
using System.Collections.Generic;
using R3;
using UnityEngine;
using ToriStudio.Framework2D.VContainer;
using ToriStudio.SoundPlayback;
using ToriStudio.WindowHosting;
using ToriStudio.MemoryRogue.Common.Localization;
using ToriStudio.MemoryRogue.Common.Logging;
using ToriStudio.MemoryRogue.Common.Message;
using ToriStudio.MemoryRogue.Common.PackageImpl.SoundPlayback;
using ToriStudio.MemoryRogue.Common.PackageImpl.WindowHosting;
using ToriStudio.MemoryRogue.Features.Cards;
using ToriStudio.MemoryRogue.Window.DeckEdit.Models;
using ToriStudio.MemoryRogue.Window.DeckEdit.Views;

namespace ToriStudio.MemoryRogue.Window.DeckEdit.Presenters
{
    /// <summary>
    /// デッキ編集ウインドウを受け持つ Presenter。上のタブで選んだデッキ1つを、所持リスト・デッキリスト・サブビューで編集する。
    /// 開くたびに今の所持カードとデッキからモデルを作り直し、保存でまとめて確定する（キャンセルはモデルを捨てるだけ）。
    /// 保存したら初期化データの OnSaved で伝え、保存先への書き戻しはマップ側の仕事（この Presenter はリポジトリを知らない）。
    /// </summary>
    public sealed class DeckEditPresenter : PresenterBase, IWindowPresenter<EmptyShowData>
    {
        private readonly ISePlayer _sePlayer;
        private readonly DeckEditWindowView _window;
        private readonly DeckEditInitData _data;
        private readonly AutoDeckRule _autoDeckRule;

        private DeckSetEditModel _set;
        private IDisposable _setSubscriptions;

        private IReadOnlyList<CardData> _availableCards = new CardData[0];
        private IReadOnlyList<CardData> _deckCards = new CardData[0];

        // 開き直しても前回のまま
        private DeckEditLayout _layout = DeckEditLayout.Both;

        private CardData _selectedCard;
        private bool _isSelectedFromDeck;

        private DeckEditModel _model => _set?.Selected;

        public bool IsOpen => _window.IsOpen;

        public DeckEditPresenter(DeckEditWindowView window, DeckEditInitData data, ISePlayer sePlayer)
        {
            _sePlayer = sePlayer;
            _window = window;
            _data = data;
            _autoDeckRule = data.AutoDeckRule ?? AutoDeckRule.Default;
        }

        protected override void OnInitialize()
        {
            _window.CancelClicked.Subscribe(_ => HandleCancel()).AddTo(Disposables);
            _window.EnemyDetailButton.RegisterClick(HandleEnemyDetail);
            _window.SaveClicked.Subscribe(_ => HandleSave()).AddTo(Disposables);
            _window.AutoClicked.Subscribe(_ => HandleAuto()).AddTo(Disposables);
            _window.ActivateClicked.Subscribe(_ => HandleActivate()).AddTo(Disposables);
            _window.ClearClicked.Subscribe(_ => HandleClear()).AddTo(Disposables);
            _window.DeckTabClicked.Subscribe(HandleDeckTabClicked).AddTo(Disposables);
            _window.LayoutClicked.Subscribe(HandleLayoutClicked).AddTo(Disposables);
            _window.CardDroppedToDeck.Subscribe(HandleCardDroppedToDeck).AddTo(Disposables);
            _window.CardDroppedToOwned.Subscribe(HandleCardDroppedToOwned).AddTo(Disposables);
            _window.SubView.AddButton.RegisterClick(HandleAdd);
            _window.SubView.RemoveButton.RegisterClick(HandleRemove);

            _window.OwnedList.Initialize(BindOwnedItem);
            _window.DeckList.Initialize(BindDeckItem);

            ApplyLabels();
        }

        protected override void OnDispose()
        {

            _window.OwnedList.Dispose();
            _window.DeckList.Dispose();

            ReleaseModel();
        }

        protected override void OnLocaleChanged()
        {
            ApplyLabels();
            if (_set != null)
            {
                Sync();
            }
        }

        public void HideImmediate()
        {
            _window.HideImmediate();
        }

        // 前回キャンセルした編集は残らない
        public void Open(EmptyShowData _)
        {
            if (_window.IsOpen) return;
            ReleaseModel();
            _set = new DeckSetEditModel(
                _data.GetOwnedCards.Invoke(),
                _data.GetDecks.Invoke(),
                _data.GetActiveIndex.Invoke(),
                _window.DeckTabCount,
                DeckRule.MaxDeckSize);
            // 開いた時点の値で下の描き直しをするので、変わったときだけ受ける
            _setSubscriptions = Disposable.Combine(
                _set.DeckChanged.Subscribe(_ => HandleModelChanged()),
                _set.SelectedIndex.Skip(1).Subscribe(_ => HandleSelectionChanged()),
                _set.ActiveIndex.Skip(1).Subscribe(_ => HandleModelChanged()));

            _selectedCard = null;
            _isSelectedFromDeck = false;

            _window.EnemyDetailButton.interactable = _data.CanOpenEnemyDetail.Invoke();
            _window.Open();
            _window.SetLayout(_layout);
            Sync();
            _window.OwnedList.ScrollToStart();
            _window.DeckList.ScrollToStart();
        }

        // 閉じる動きの間もリストのスクロールで描き直しが走るので、モデルは次に開くまで持っておく
        public void Close()
        {
            _window.Close();
        }

        private void ApplyLabels()
        {
            string title = LocalizationHelper.GetUiText(UiTextKey.DeckEdit);
            _window.EnemyDetailLabel.SetText(LocalizationHelper.GetUiText(UiTextKey.EnemyDetail));
            _window.SetTexts(
                title,
                LocalizationHelper.GetUiText(UiTextKey.OwnedCards),
                LocalizationHelper.GetUiText(UiTextKey.Cancel),
                LocalizationHelper.GetUiText(UiTextKey.Save),
                LocalizationHelper.GetUiText(UiTextKey.AutoBuild),
                LocalizationHelper.GetUiText(UiTextKey.ActiveDeck),
                LocalizationHelper.GetUiText(UiTextKey.SetActiveDeck));
            _window.SetLayoutTexts(new[]
            {
                LocalizationHelper.GetUiText(UiTextKey.DeckEditLayoutAll),
                LocalizationHelper.GetUiText(UiTextKey.DeckEditLayoutDeck),
                LocalizationHelper.GetUiText(UiTextKey.DeckEditLayoutOwned),
            });
        }

        private void HandleCancel()
        {
            if (_set == null || !_set.IsDirty)
            {
                Close();
                return;
            }

            OpenConfirm(
                LocalizationHelper.GetUiText(UiTextKey.DiscardChangesMessage),
                null,
                LocalizationHelper.GetUiText(UiTextKey.DiscardChangesOk),
                HandleDiscardConfirmed);
        }

        // アクティブでないデッキは過不足があっても保存できる
        private void HandleSave()
        {
            if (!_set.IsSaveValid)
            {
                var active = _set.GetDeck(_set.ActiveIndex.CurrentValue);
                string deckNumber = (_set.ActiveIndex.CurrentValue + 1).ToString("00");
                MessageUseCase.ShowMessage(string.Format(
                    LocalizationHelper.GetUiText(UiTextKey.ActiveDeckSizeRequired),
                    deckNumber,
                    active.MaxDeckSize,
                    active.DeckCount));
                return;
            }

            if (!_set.IsDirty)
            {
                Close();
                return;
            }

            OpenConfirm(
                LocalizationHelper.GetUiText(UiTextKey.SaveChangesConfirm),
                null,
                LocalizationHelper.GetUiText(UiTextKey.SaveChangesOk),
                HandleSaveConfirmed);
        }

        // 個数は問わない（確かめるのは保存のとき）
        private void HandleActivate()
        {
            if (_set == null) return;
            _set.TryActivateSelected();
        }

        private void HandleDeckTabClicked(int index)
        {
            _set?.Select(index);
        }

        // 所持リストだけのときはデッキリストが見えないので、拡大表示の「−」も出す
        private void HandleLayoutClicked(DeckEditLayout layout)
        {
            if (_layout == layout) return;
            _layout = layout;
            _window.SetLayout(_layout);
            if (_set != null)
            {
                Sync();
            }
        }

        private void HandleSelectionChanged()
        {
            _selectedCard = null;
            _isSelectedFromDeck = false;
            Sync();
            _window.OwnedList.ScrollToStart();
            _window.DeckList.ScrollToStart();
        }

        // 今の中身が置き換わるので、どのデッキかを添えて確かめる。保存はしない
        private void HandleAuto()
        {
            if (_set == null) return;
            OpenConfirm(
                LocalizationHelper.GetUiText(UiTextKey.AutoBuildConfirm),
                DeckName(_set.SelectedIndex.CurrentValue),
                LocalizationHelper.GetUiText(UiTextKey.AutoBuildOk),
                HandleAutoConfirmed);
        }

        // 保存はしない（キャンセルすれば元に戻る）
        private void HandleClear()
        {
            if (_set == null || _model.DeckCount == 0) return;
            OpenConfirm(
                LocalizationHelper.GetUiText(UiTextKey.ClearDeckConfirm),
                DeckName(_set.SelectedIndex.CurrentValue),
                LocalizationHelper.GetUiText(UiTextKey.ClearDeckOk),
                HandleClearConfirmed);
        }

        private void OpenConfirm(string message, string detail, string ok, Action onOk)
        {
            _data.Confirm.Show(new ConfirmShowData(
                message,
                detail,
                ok,
                LocalizationHelper.GetUiText(UiTextKey.Back),
                onOk));
        }

        private void HandleDiscardConfirmed()
        {
            GameLog.Info("--- デッキ編集を破棄して閉じます ---");
            Close();
        }

        private void HandleSaveConfirmed()
        {
            _data.OnSaved.Invoke(_set.CreateDecks(), _set.ActiveIndex.CurrentValue);
            Close();
        }

        private void HandleAutoConfirmed()
        {
            _model.ReplaceDeck(AutoDeckBuilder.Build(_model.CreateOwnedCards(), _autoDeckRule));
        }

        private void HandleClearConfirmed()
        {
            _model.ReplaceDeck(new CardData[0]);
        }

        private string DeckName(int index)
        {
            return $"{LocalizationHelper.GetUiText(UiTextKey.DeckCards)} {index + 1:00}";
        }

        private void HandleEnemyDetail()
        {
            _data.OnEnemyDetailClicked.Invoke();
        }

        private void ReleaseModel()
        {
            if (_set == null) return;
            _setSubscriptions.Dispose();
            _set = null;
        }

        private void Sync()
        {
            _availableCards = _model.CreateAvailableCards();
            _deckCards = _model.CreateDeckCards();

            _window.OwnedList.SetItemCount(_availableCards.Count);
            _window.DeckList.SetItemCount(_deckCards.Count);
            _window.DeckCountView.SetCount(_model.DeckCount, _model.MaxDeckSize);
            _window.ShowDecks(
                DeckName(_set.SelectedIndex.CurrentValue),
                _set.SelectedIndex.CurrentValue,
                _set.ActiveIndex.CurrentValue);
            _window.ShowDeckSummary(DeckName(_set.SelectedIndex.CurrentValue), _model.DeckCount, _model.MaxDeckSize);
            _window.SetClearInteractable(_model.DeckCount > 0);

            SyncSubView();
        }

        // 増減でボタンの活性やバッジが変わるので、開いたままでも出し直す
        private void SyncSubView()
        {
            if (_selectedCard == null)
            {
                _window.SubView.Hide();
                return;
            }

            var status = $"{LocalizationHelper.GetUiText(UiTextKey.DeckCards)} {_model.GetDeckCount(_selectedCard)} / " +
                         $"{LocalizationHelper.GetUiText(UiTextKey.OwnedCards)} {_model.GetAvailableCount(_selectedCard)}";

            _window.SubView.Show(
                _selectedCard,
                status,
                canAdd: _model.CanAddToDeck(_selectedCard),
                showRemove: _isSelectedFromDeck || _layout == DeckEditLayout.OwnedOnly,
                canRemove: _model.CanRemoveFromDeck(_selectedCard));
        }

        private void BindOwnedItem(int index, RectTransform item)
        {
            var card = _availableCards[index];
            bool isSelected = !_isSelectedFromDeck && card == _selectedCard;
            item.GetComponent<DeckEditCardView>().Bind(
                card,
                _model.GetAvailableCount(card),
                isSelected,
                HandleOwnedCardClicked);
        }

        private void BindDeckItem(int index, RectTransform item)
        {
            var card = _deckCards[index];
            bool isSelected = _isSelectedFromDeck && card == _selectedCard;
            item.GetComponent<DeckEditCardView>().Bind(
                card,
                _model.GetDeckCount(card),
                isSelected,
                HandleDeckCardClicked);
        }

        private void HandleOwnedCardClicked(CardData card)
        {
            if (_model == null) return;
            _selectedCard = card;
            _isSelectedFromDeck = false;
            SyncSelection();
        }

        private void HandleDeckCardClicked(CardData card)
        {
            if (_model == null) return;
            _selectedCard = card;
            _isSelectedFromDeck = true;
            SyncSelection();
        }

        private void SyncSelection()
        {
            _window.OwnedList.Refresh();
            _window.DeckList.Refresh();
            SyncSubView();
        }

        private void HandleAdd()
        {
            _model?.TryAddToDeck(_selectedCard);
        }

        private void HandleRemove()
        {
            _model?.TryRemoveFromDeck(_selectedCard);
        }

        private void HandleCardDroppedToDeck(CardData card)
        {
            if (_model == null) return;
            if (!_model.CanAddToDeck(card))
            {
                _sePlayer.PlaySe(SeId.Error);
                if (!DeckRule.CanAddCopy(card, _model.GetDeckCount(card)))
                {
                    MessageUseCase.ShowMessage(string.Format(
                        LocalizationHelper.GetUiText(UiTextKey.DeckLimitReached),
                        CardTextHelper.GetName(card),
                        card.MaxCopiesInDeck));
                }
                return;
            }

            _sePlayer.PlaySe(SeId.MemoryWrite);
            _selectedCard = card;
            _isSelectedFromDeck = true;
            _model.TryAddToDeck(card);
        }

        private void HandleCardDroppedToOwned(CardData card)
        {
            if (_model == null || !_model.CanRemoveFromDeck(card)) return;

            _sePlayer.PlaySe(SeId.CardReturn);
            _selectedCard = card;
            _isSelectedFromDeck = false;
            _model.TryRemoveFromDeck(card);
        }

        private void HandleModelChanged()
        {
            Sync();
        }
    }
}
