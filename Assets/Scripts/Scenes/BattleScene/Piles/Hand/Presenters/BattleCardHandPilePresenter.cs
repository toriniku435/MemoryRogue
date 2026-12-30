using System;
using System.Collections.Generic;
using R3;
using UnityEngine;
using ToriStudio.SoundPlayback;
using ToriStudio.MemoryRogue.Common.Interaction;
using ToriStudio.MemoryRogue.Common.Localization;
using ToriStudio.MemoryRogue.Common.Message;
using ToriStudio.MemoryRogue.Common.PackageImpl.SoundPlayback;
using ToriStudio.MemoryRogue.Features.Battle;
using ToriStudio.MemoryRogue.Features.Cards;
using ToriStudio.MemoryRogue.Features.Units;
using ToriStudio.MemoryRogue.BattleScene.Shared;

namespace ToriStudio.MemoryRogue.BattleScene.Piles
{
    /// <summary>
    /// 手札のカードへの操作（選ぶ・浮かせる・使う）と、どの1枚を浮かせるかを受け持つ。
    /// どの入力でどの操作をするかは IHandInteraction に、View の出し入れと並べ方は BattleHandLayout に、パージの選択は BattleHandPurgePresenter に任せる。
    /// 使う・対象を選ばせるは司令塔（BattleTargetingFlow）に知らせるだけで、どこへ向けるか・対象待ちの状態は持たない。
    /// </summary>
    public sealed class BattleCardHandPilePresenter : CardPilePresenterBase, IHandOperations
    {
        private const float SelectedCardOffsetY = 40f;

        private readonly ISePlayer _sePlayer;
        private readonly HandViews _views;
        private readonly CardFlightAnchors _anchors;
        private readonly ReadOnlyReactiveProperty<bool> _isInputOpen;
        private readonly Func<bool> _isReturningToHand;
        private readonly CardSelectionModel _selectionModel;
        private readonly BattleCardPilesTargetingAccess _targeting;
        private readonly BattleCardQueueUseCase _queueUseCase;
        private readonly UnitStatusModel _playerStatus;
        private readonly ExecutionQueueModel _queueModel;
        private readonly CardPreviewModel _previewModel;
        private readonly BattleHandLayout _layout;
        private readonly IHandInteraction _interaction;
        private readonly BattleHandPurgePresenter _purge;

        // 対象を待つ1枚は View で覚える。CardData は共有参照なので、同じカードが複数あると PendingCard では区別できない
        private BattleCardView _pendingCardView;

        // 対象を選んで積まれると「対象待ちが解ける → 手札から抜ける」の順に通知が来るので、抜ける1枚をここで覚えておく
        private BattleCardView _releasedCardView;

        private BattleCardView _inspectedCardView;
        private bool _isConfirmingPurge;

        public RectTransform PendingCardTransform => _pendingCardView != null ? _pendingCardView.RectTransform : null;
        private bool IsSelectingTarget => _targeting.PendingCard.CurrentValue != null;
        bool IHandOperations.IsChoosingPurge => _purge.IsChoosing;
        BattleCardView IHandOperations.PendingView => _pendingCardView;
        BattleCardView IHandOperations.InspectedView => _inspectedCardView;

        public BattleCardHandPilePresenter(
            CardPileModel cardPileModel,
            ReadOnlyReactiveProperty<bool> isInputOpen,
            Func<bool> isReturningToHand,
            CardSelectionModel selectionModel,
            BattleCardPilesTargetingAccess targeting,
            HandViews views,
            CardFlightAnchors anchors,
            BattleCardQueueUseCase queueUseCase,
            UnitStatusModel playerStatus,
            ExecutionQueueModel queueModel,
            CardPreviewModel previewModel,
            InteractionMode interactionMode,
            ISePlayer sePlayer)
            : base(cardPileModel)
        {
            _sePlayer = sePlayer;
            _isInputOpen = isInputOpen;
            _isReturningToHand = isReturningToHand;
            _selectionModel = selectionModel;
            _targeting = targeting;
            _views = views;
            _anchors = anchors;
            _queueUseCase = queueUseCase;
            _playerStatus = playerStatus;
            _queueModel = queueModel;
            _previewModel = previewModel;
            _interaction = interactionMode == InteractionMode.Touch
                ? (IHandInteraction)new TouchHandInteraction(this)
                : new PointerHandInteraction(this);
            _layout = new BattleHandLayout(views.CardViewPrefab, (RectTransform)views.HandParent, Bind);
            _purge = new BattleHandPurgePresenter(
                selectionModel,
                queueUseCase,
                views.PurgePicker,
                _layout.IndexOf,
                sePlayer);
        }

        protected override void OnInitialize()
        {
            base.OnInitialize();
            _purge.Initialize();
            _views.CancelArea.Clicked.Subscribe(_ => HandleEmptyAreaClicked()).AddTo(Disposables);
            _playerStatus.Stamina.Subscribe(_ => RefreshPlayable()).AddTo(Disposables);
            // 始まりの値で手札を動かさない
            _targeting.PendingCard.Skip(1).Subscribe(HandlePendingCardChanged).AddTo(Disposables);
            _selectionModel.PurgeChoice.Skip(1).Subscribe(_ => HandlePurgeChoiceChanged()).AddTo(Disposables);
            _selectionModel.PurgeConfirmRequested.Subscribe(_ => HandlePurgeConfirmed()).AddTo(Disposables);
            _queueModel.Changed.Subscribe(_ => RefreshPlayable()).AddTo(Disposables);
            _isInputOpen.Skip(1).Subscribe(HandleInputOpenChanged).AddTo(Disposables);
            RefreshPlayable();
        }

        protected override void OnDispose()
        {
            base.OnDispose();
            _purge.Dispose();
            _interaction.Dispose();
        }

        protected override void Sync(CardPileModel cardPileModel)
        {
            if (_isConfirmingPurge) return;

            if (_views.HandLabel != null)
            {
                _views.HandLabel.SetText(LocalizationHelper.GetUiText(UiTextKey.HandLabel));
            }

            // 抜けた札の行き先は、覚えている札で見分ける: 積んだ1枚は実行リスト、パージに回した札はパージ、ほかは捨て札
            var released = _releasedCardView;
            var leaving = new HashSet<BattleCardView>(_purge.LeavingViews);
            var preferredRemoval = new HashSet<BattleCardView>(leaving);
            if (released != null)
            {
                preferredRemoval.Add(released);
            }
            _releasedCardView = null;

            var entered = new List<BattleCardView>();
            var removed = new List<BattleCardView>();
            _layout.Diff(cardPileModel.Cards, preferredRemoval, entered, removed);

            foreach (var view in removed)
            {
                if (view == _pendingCardView)
                {
                    _pendingCardView = null;
                }
                if (view == _inspectedCardView)
                {
                    _inspectedCardView = null;
                }
                view.SetPurgeMarked(false);
                if (leaving.Contains(view) && _anchors.Purge != null)
                {
                    _layout.PlayExit(view, CardExitStyle.Discard, _anchors.Purge);
                }
                else if (view == released)
                {
                    _layout.PlayExit(view, CardExitStyle.Upload, _anchors.ExecutionQueue);
                }
                else
                {
                    _layout.PlayExit(view, CardExitStyle.Discard, _anchors.Discard);
                }
            }
            _purge.ClearLeaving();

            var enterFrom = _isReturningToHand.Invoke() ? _anchors.ExecutionQueue : _anchors.Deck;
            RepositionCards(entered, enterFrom);
            RefreshPlayable();
        }

        public RectTransform FindCardTransform(string cardId)
        {
            foreach (var view in _layout.Views)
            {
                if (view != null && view.gameObject.activeInHierarchy && view.CardData != null && view.CardData.Id == cardId) return view.RectTransform;
            }
            return null;
        }

        public void OnTargetPickerPointerChanged(bool isOver)
        {
            _interaction.OnPickerPointerChanged(isOver);
        }

        bool IHandOperations.CanOperate(BattleCardView view) => CanOperate(view);

        bool IHandOperations.NeedsTargetChoice(BattleCardView view)
        {
            return _queueUseCase.CanSelectCard(view.CardData) && _targeting.NeedsTargetChoice.Invoke(view.CardData);
        }

        void IHandOperations.Play(BattleCardView view) => Play(view);
        void IHandOperations.Select(BattleCardView view) => Select(view);
        void IHandOperations.Inspect(BattleCardView view) => Inspect(view);

        void IHandOperations.Lower(BattleCardView view)
        {
            if (view != _inspectedCardView) return;
            _inspectedCardView = null;
            RepositionCards(null, null);
        }

        void IHandOperations.TogglePurgeMark(BattleCardView view)
        {
            if (!_purge.ToggleMark(view)) return;
            RepositionCards(null, null);
        }

        void IHandOperations.ShowPreview(BattleCardView view) => _previewModel.Show(view, view.CardData);
        void IHandOperations.HidePreview(BattleCardView view) => _previewModel.Hide(view);

        void IHandOperations.CancelTargetSelection() => CancelTargetChoice();

        // View ごとにコールバックを作ることで、どの1枚が押されたかを特定する
        private void Bind(BattleCardView view, CardData cardData)
        {
            view.Bind(
                cardData,
                onClicked: () => _interaction.OnCardClicked(view),
                onHovered: () => _interaction.OnCardDwelled(view),
                onHoverChanged: isHovered => _interaction.OnCardPointerChanged(view, isHovered));
        }

        // 候補パネルが開いていても、司令塔は優先ターゲットに向けて積む（別の敵にしたいときはパネルで選ぶ）
        private void Play(BattleCardView cardView)
        {
            CancelTargetChoice();
            if (!CheckPlayable(cardView)) return;

            _releasedCardView = cardView;
            _targeting.OnPlayRequested.Invoke(cardView.CardData, _layout.IndexOf(cardView));
            // 積めば手札から抜ける（パージの選択に入る）ときに、この呼び出しの中で使われて空になる
            if (_releasedCardView == cardView)
            {
                _releasedCardView = null;
                RefusePlay(cardView);
                return;
            }

            _inspectedCardView = null;
            _sePlayer.PlaySe(SeId.CardSelect);
            RepositionCards(null, null);
        }

        private void RefusePlay(BattleCardView cardView)
        {
            _sePlayer.PlaySe(SeId.Error);
            Inspect(cardView);
        }

        private void CancelTargetChoice()
        {
            if (!IsSelectingTarget) return;
            _targeting.OnTargetChoiceCancelled.Invoke();
        }

        private void HandlePurgeChoiceChanged()
        {
            if (_purge.IsChoosing)
            {
                // 対象選択の終わりで「抜けるはずの1枚」になった View を、そのまま浮かせておく
                var source = _releasedCardView;
                _releasedCardView = null;
                _purge.Begin(source);
            }
            else
            {
                _purge.End();
            }
            RefreshPlayable();
            RepositionCards(null, null);
        }

        // 積めたら、元のカードは実行リストへ、選んだ手札はパージの山へ飛ぶ。
        // 通知は1枚抜けるたびに来るが、途中で Sync すると残りの行き先を忘れ、同じカードも取り違えるので、抜け終えてから1回だけ行う
        private void HandlePurgeConfirmed()
        {
            if (!_purge.IsChoosing) return;

            _releasedCardView = _purge.SourceView;
            bool isQueued;
            _isConfirmingPurge = true;
            try
            {
                isQueued = _purge.Confirm();
            }
            finally
            {
                _isConfirmingPurge = false;
            }

            if (isQueued)
            {
                Sync(Pile);
            }
            else
            {
                _releasedCardView = null;
            }
        }

        private bool CanOperate(BattleCardView cardView)
        {
            return _isInputOpen.CurrentValue && _layout.Contains(cardView);
        }

        // 使えなければ理由を出す
        private bool CheckPlayable(BattleCardView cardView)
        {
            var refusal = _queueUseCase.GetRefusal(cardView.CardData);
            if (refusal == CardQueueRefusal.None) return true;

            MessageUseCase.ShowMessage(LocalizationHelper.GetUiText(refusal.ToUiTextKey()));
            RefusePlay(cardView);
            return false;
        }

        private void Select(BattleCardView cardView)
        {
            if (!CheckPlayable(cardView)) return;

            // 対象待ちに入った通知はこの呼び出しの中で飛ぶので、先に覚えておく
            _pendingCardView = cardView;
            _inspectedCardView = null;
            _targeting.OnTargetChoiceRequested.Invoke(cardView.CardData, _layout.IndexOf(cardView));
            _sePlayer.PlaySe(SeId.CardSelect);
            RepositionCards(null, null);
        }

        // 前のカードの選択は外す（浮いているのはこのカードなのに、前のカードの対象が光ったままにならないように）
        private void Inspect(BattleCardView cardView)
        {
            _sePlayer.PlaySe(SeId.Hover);
            _inspectedCardView = cardView;
            CancelTargetChoice();
            RepositionCards(null, null);
        }

        private void HandleEmptyAreaClicked()
        {
            _inspectedCardView = null;
            if (IsSelectingTarget || _purge.IsChoosing)
            {
                _sePlayer.PlaySe(SeId.Cancel);
                CancelTargetChoice();
                _queueUseCase.CancelPurgeChoice();
            }
            else
            {
                RepositionCards(null, null);
            }
        }

        // 閉じたあとに抜ける札（ターン終わりに捨てる手札）を、積んだ札と取り違えないよう覚えを捨てる
        private void HandleInputOpenChanged(bool isOpen)
        {
            if (!isOpen)
            {
                _releasedCardView = null;
                if (_inspectedCardView != null)
                {
                    _inspectedCardView = null;
                    RepositionCards(null, null);
                }
            }
            RefreshPlayable();
        }

        // 積めない間とパージの選択中は何も暗くしない（そもそも選べないか、どれでも選べるため）
        private void RefreshPlayable()
        {
            bool isInputOpen = _isInputOpen.CurrentValue;
            foreach (var view in _layout.Views)
            {
                bool isPlayable = !isInputOpen || _purge.IsChoosing || _queueUseCase.CanSelectCard(view.CardData);
                bool isCostShort = isInputOpen && !_purge.IsChoosing && !_queueUseCase.CanAfford(view.CardData);
                view.SetPlayable(isPlayable, isCostShort);
            }
        }

        private void HandlePendingCardChanged(CardData cardData)
        {
            if (cardData == null)
            {
                // 対象選択を経ずに積んだときは、抜ける1枚を既に覚えているので上書きしない
                if (_pendingCardView != null)
                {
                    _releasedCardView = _pendingCardView;
                }
                _pendingCardView = null;
            }

            RepositionCards(null, null);
        }

        private void RepositionCards(List<BattleCardView> entered, Transform enterFrom)
        {
            var lifted = _pendingCardView ?? _purge.SourceView ?? _inspectedCardView;
            _layout.Reposition(entered, enterFrom, lifted, LiftOf, IsSelected);
            _interaction.OnLiftedChanged(lifted);
        }

        private bool IsSelected(BattleCardView view) => view == _pendingCardView || view == _purge.SourceView;

        private float LiftOf(BattleCardView view)
        {
            if (IsSelected(view) || view == _inspectedCardView) return SelectedCardOffsetY;
            return _purge.IsMarked(view) ? SelectedCardOffsetY * 0.5f : 0f;
        }
    }
}
