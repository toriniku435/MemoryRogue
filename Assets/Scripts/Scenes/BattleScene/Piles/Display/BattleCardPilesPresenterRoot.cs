using System;
using System.Collections.Generic;
using UnityEngine;
using ToriStudio.Framework2D.VContainer;
using ToriStudio.MemoryRogue.Features.Battle;
using ToriStudio.MemoryRogue.Features.Cards;
using ToriStudio.MemoryRogue.Foundation.Localization;

namespace ToriStudio.MemoryRogue.BattleScene.Piles
{
    /// <summary>
    /// カードの置き場の表示の Presenter を作って持ち、逆順に破棄する。判断は中の Presenter・UseCase・モデルが持つ。
    /// 手札を最初に作る: 後から作られる対象の候補一覧が、対象を待つカードの位置を（司令塔を通して）聞くため。
    /// </summary>
    public sealed class BattleCardPilesPresenterRoot : IDisposable
    {
        private readonly BattleCardPilesContext _context;
        private readonly BattleCardPilesConnections _connections;
        private readonly PlayerInputModel _input;
        private readonly CardFlightAnchors _anchors;
        private readonly PresenterGroup _presenters = new PresenterGroup();

        private BattleCardHandPilePresenter _hand;

        public RectTransform PendingCardTransform => _hand?.PendingCardTransform;

        public BattleCardPilesPresenterRoot(
            BattleCardPilesContext context,
            BattleCardPilesConnections connections,
            PlayerInputModel input,
            CardFlightAnchors anchors)
        {
            _context = context;
            _connections = connections;
            _input = input;
            _anchors = anchors;
        }

        public void Initialize()
        {
            var views = _context.Views;
            var piles = _context.Piles;
            var queue = piles.ExecutionQueue;
            _hand = _presenters.Add(new BattleCardHandPilePresenter(
                piles.Hand,
                _input.IsOpen,
                () => piles.IsReturningToHand,
                piles.Selection,
                _connections.Targeting,
                views.Hand,
                _anchors,
                _context.QueueUseCase,
                _context.Player,
                queue,
                _context.Preview,
                _context.InteractionMode,
                _context.SePlayer));
            if (views.Hand.HandEmptyView != null)
            {
                _presenters.Add(new BattleHandEmptyPresenter(
                    views.Hand.HandEmptyView,
                    piles.Hand,
                    queue,
                    _input.IsOpen,
                    _context.Player));
            }
            // 山札の中身は見せない（引く順が分かってしまう）
            _presenters.Add(new CardPileCountPresenter(piles.Deck, views.Piles.Deck, UiTextKey.DeckPile));
            _presenters.Add(new CardPileCountPresenter(
                piles.Discard,
                views.Piles.Discard,
                UiTextKey.DiscardPile,
                () => _connections.Listeners.OnDiscardPileClicked.Invoke(new List<CardData>(piles.Discard.Cards))));
            _presenters.Add(new CardPileCountPresenter(
                piles.Purge,
                views.Piles.Purge,
                UiTextKey.PurgePile,
                () => _connections.Listeners.OnPurgeClicked.Invoke(new List<CardData>(piles.Purge.Cards))));
            _presenters.Add(new BattleExecutionQueuePresenter(
                queue,
                _input.IsOpen,
                () => piles.IsTakingNextQueuedCard,
                views.ExecutionQueue,
                _anchors,
                _context.QueueUseCase,
                _context.Focus,
                _context.Preview,
                piles.Selection,
                _context.InteractionMode,
                _context.SePlayer));
        }

        public void Dispose()
        {
            _presenters.Dispose();
            _hand = null;
        }

        public void OnTargetPickerPointerChanged(bool isOver) => _hand?.OnTargetPickerPointerChanged(isOver);

        // 左から最初の1枚。無ければ null（チュートリアルが指す）
        public RectTransform FindCardTransform(string cardId) => _hand?.FindCardTransform(cardId);
    }
}
