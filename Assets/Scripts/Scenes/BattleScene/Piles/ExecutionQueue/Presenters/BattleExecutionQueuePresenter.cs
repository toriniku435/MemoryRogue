using System;
using System.Collections.Generic;
using R3;
using UnityEngine;
using ToriStudio.Framework2D.VContainer;
using ToriStudio.SoundPlayback;
using ToriStudio.MemoryRogue.Common.Interaction;
using ToriStudio.MemoryRogue.Common.Localization;
using ToriStudio.MemoryRogue.Common.PackageImpl.SoundPlayback;
using ToriStudio.MemoryRogue.Features.Battle;
using ToriStudio.MemoryRogue.BattleScene.Shared;

namespace ToriStudio.MemoryRogue.BattleScene.Piles
{
    /// <summary>
    /// 実行リスト（積んだカードの並び）と実行ボタンを画面に出し、操作をユースケースへ渡す。
    /// 実行ボタンはリストの一部として使うので、別の Presenter に割らない。積む・戻す・実行するのはユースケースの仕事
    /// </summary>
    public sealed class BattleExecutionQueuePresenter : PresenterBase
    {
        private const float CardSpacing = 16f;

        private readonly ISePlayer _sePlayer;
        private readonly ExecutionQueueModel _queueModel;
        private readonly ReadOnlyReactiveProperty<bool> _isInputOpen;
        private readonly Func<bool> _isTakingNextQueuedCard;
        private readonly ExecutionQueueViews _views;
        private readonly CardFlightAnchors _anchors;
        private readonly BattleCardQueueUseCase _queueUseCase;
        private readonly TargetFocusModel _focusModel;
        private readonly CardPreviewModel _previewModel;
        private readonly CardSelectionModel _selectionModel;

        // タッチでは、1回目のタップで説明と矢印を出し、2回目で手札に戻す
        private readonly bool _isTouch;
        private QueuedCard _focusedByTap;

        // QueuedCard は積むたびに作られる別インスタンスなので、同じカードが2枚積まれていても View を区別できる
        private readonly Dictionary<QueuedCard, QueuedCardView> _cardViews = new Dictionary<QueuedCard, QueuedCardView>();
        private readonly Dictionary<QueuedCard, int> _slotIndices = new Dictionary<QueuedCard, int>();
        private readonly Stack<QueuedCardView> _pool = new Stack<QueuedCardView>();

        // 消え方（手札へ落ちる）を選ぶために覚えておく
        private QueuedCard _returningCard;

        public BattleExecutionQueuePresenter(
            ExecutionQueueModel queueModel,
            ReadOnlyReactiveProperty<bool> isInputOpen,
            Func<bool> isTakingNextQueuedCard,
            ExecutionQueueViews views,
            CardFlightAnchors anchors,
            BattleCardQueueUseCase queueUseCase,
            TargetFocusModel focusModel,
            CardPreviewModel previewModel,
            CardSelectionModel selectionModel,
            InteractionMode interactionMode,
            ISePlayer sePlayer)
        {
            _isTouch = interactionMode == InteractionMode.Touch;
            _sePlayer = sePlayer;
            _queueModel = queueModel;
            _isInputOpen = isInputOpen;
            _isTakingNextQueuedCard = isTakingNextQueuedCard;
            _views = views;
            _anchors = anchors;
            _queueUseCase = queueUseCase;
            _focusModel = focusModel;
            _previewModel = previewModel;
            _selectionModel = selectionModel;
        }

        protected override void OnInitialize()
        {
            _views.ExecuteButton.RegisterClick(HandleExecuteClicked);
            _queueModel.Changed.Subscribe(_ => Sync()).AddTo(Disposables);
            _isInputOpen.Subscribe(_ => RefreshExecuteButton()).AddTo(Disposables);
            _selectionModel.PurgeChoice.Subscribe(_ => RefreshExecuteButton()).AddTo(Disposables);
            _selectionModel.PurgeChosenCount.Subscribe(_ => RefreshExecuteButton()).AddTo(Disposables);
            if (_isTouch)
            {
                _previewModel.Owner.Subscribe(_ => RefreshTapSelection()).AddTo(Disposables);
            }

            Sync();
        }

        protected override void OnLocaleChanged()
        {
            Sync();
        }

        private void Sync()
        {
            RefreshExecuteButton();

            var queuedCards = _queueModel.Cards;

            var removed = new List<QueuedCard>();
            foreach (var queued in _cardViews.Keys)
            {
                if (!Contains(queuedCards, queued))
                {
                    removed.Add(queued);
                }
            }
            foreach (var queued in removed)
            {
                PlayExit(queued);
            }
            _returningCard = null;

            for (int i = 0; i < queuedCards.Count; i++)
            {
                var queued = queuedCards[i];
                var target = SlotPosition(i);
                bool isNew = !_cardViews.TryGetValue(queued, out var view);
                if (isNew)
                {
                    view = Rent();
                    _cardViews.Add(queued, view);
                }

                // 並べ替えで位置が変わるので、位置を閉じ込めたコールバックを毎回渡し直す
                int index = i;
                view.Bind(
                    queued.Card,
                    onClicked: () => HandleCardClicked(queued, index),
                    onMoveLeft: () => _queueUseCase.SwapQueuedCards(index, index - 1),
                    onMoveRight: () => _queueUseCase.SwapQueuedCards(index, index + 1),
                    onHoverChanged: isHovered => HandleHoverChanged(queued, isHovered));
                view.SetMovable(canMoveLeft: index > 0, canMoveRight: index < queuedCards.Count - 1);
                view.SetHoverEnabled(!_isTouch);

                if (isNew)
                {
                    _sePlayer.PlaySe(SeId.MemoryWrite);
                    // 差し込みの演出は View が有効になったとき自分で出す
                    view.Place(target);
                    view.SetActive(true);
                }
                else if (_slotIndices[queued] != i)
                {
                    view.MoveToSlot(target);
                }
                _slotIndices[queued] = i;
            }

            if (_isTouch)
            {
                RefreshTapSelection();
            }
        }

        private bool Contains(IReadOnlyList<QueuedCard> queuedCards, QueuedCard queued)
        {
            for (int i = 0; i < queuedCards.Count; i++)
            {
                if (queuedCards[i] == queued) return true;
            }
            return false;
        }

        private QueuedCardView Rent()
        {
            if (_pool.Count > 0) return _pool.Pop();
            var view = ManagedComponentInitializeHelper.Instantiate(_views.QueuedCardViewPrefab, _views.QueueParent);
            view.SetActive(false);
            return view;
        }

        private void PlayExit(QueuedCard queued)
        {
            var view = _cardViews[queued];
            _cardViews.Remove(queued);
            _slotIndices.Remove(queued);

            var list = (RectTransform)_views.QueueParent;
            var from = view.RectTransform.anchoredPosition;
            CardExitStyle style;
            Vector2 destination;
            if (queued == _returningCard)
            {
                _sePlayer.PlaySe(SeId.CardReturn);
                style = CardExitStyle.Return;
                destination = CardLayoutUtility.ToChildAnchoredPosition(list, _anchors.Hand);
            }
            else if (_isTakingNextQueuedCard.Invoke())
            {
                _sePlayer.PlaySe(SeId.CardExecute);
                style = CardExitStyle.Execute;
                destination = from + Vector2.up * 120f;
            }
            else
            {
                style = CardExitStyle.Discard;
                destination = CardLayoutUtility.ToChildAnchoredPosition(list, _anchors.Discard);
            }

            view.PlayExit(destination, style, () =>
            {
                view.SetActive(false);
                _pool.Push(view);
            });
        }

        private void HandleHoverChanged(QueuedCard queued, bool isHovered)
        {
            if (isHovered)
            {
                _focusModel.Focus(queued.Target);
                _previewModel.Show(queued, queued.Card);
            }
            else
            {
                _focusModel.Unfocus(queued.Target);
                _previewModel.Hide(queued);
            }
        }

        private void HandleCardClicked(QueuedCard queued, int index)
        {
            if (_isTouch && _previewModel.Owner.CurrentValue != queued)
            {
                _previewModel.Show(queued, queued.Card);
                return;
            }
            HandleReturnClicked(queued, index);
        }

        private void RefreshTapSelection()
        {
            foreach (var pair in _cardViews)
            {
                pair.Value.SetPinned(_previewModel.Owner.CurrentValue == pair.Key);
            }

            var selected = _previewModel.Owner.CurrentValue as QueuedCard;
            if (selected != null && !_cardViews.ContainsKey(selected))
            {
                selected = null;
            }
            if (selected == _focusedByTap) return;

            if (_focusedByTap != null)
            {
                _focusModel.Unfocus(_focusedByTap.Target);
            }
            _focusedByTap = selected;
            if (selected != null)
            {
                _focusModel.Focus(selected.Target);
            }
        }

        private void HandleReturnClicked(QueuedCard queued, int index)
        {
            _returningCard = queued;
            _queueUseCase.ReturnQueuedCardToHand(index);
        }

        // シーンに置いた番号付きの枠と実行の順番が一致するよう、枚数ではなく上限ぶんの枠で並べて左から詰める
        private Vector2 SlotPosition(int index)
        {
            // プレハブ自体を縮小してあるので、見た目の幅はスケールを掛けたもの
            var prefabRect = (RectTransform)_views.QueuedCardViewPrefab.transform;
            float cardWidth = prefabRect.rect.width * prefabRect.localScale.x;
            int slotCount = Mathf.Max(_queueModel.MaxCount, _queueModel.Count);
            float totalWidth = slotCount * cardWidth + (slotCount - 1) * CardSpacing;
            float startX = -totalWidth / 2f + cardWidth / 2f;
            return new Vector2(startX + index * (cardWidth + CardSpacing), 0f);
        }

        // パージする手札を選んでいる間は、パネルの決定ボタンと同じ「決定」になる
        private void RefreshExecuteButton()
        {
            bool choosingPurge = _selectionModel.IsChoosingPurge;
            _views.ExecuteButtonLabel.SetText(LocalizationHelper.GetUiText(choosingPurge ? UiTextKey.PurgeConfirm : UiTextKey.Execute));
            _views.ExecuteButton.interactable = _isInputOpen.CurrentValue
                && (!choosingPurge || _selectionModel.CanConfirmPurge);
        }

        private void HandleExecuteClicked()
        {
            if (_selectionModel.IsChoosingPurge)
            {
                _selectionModel.RequestPurgeConfirm();
                return;
            }
            _queueUseCase.RequestExecute();
        }
    }
}
