using R3;
using ToriStudio.Framework2D.VContainer;
using ToriStudio.MemoryRogue.Features.Cards;
using ToriStudio.MemoryRogue.BattleScene.Shared;

namespace ToriStudio.MemoryRogue.BattleScene.Monitor
{
    /// <summary>
    /// 指しているカードを詳細パネルに大きく見せる。何も指していなければ対象選択中のカードを見せ続け、
    /// 候補一覧へカーソルを動かす間も効果を読めるようにする。持ち主だけでカードが無い（状態効果の説明を開いた）ときは閉じる
    /// </summary>
    public sealed class BattleCardDetailPresenter : PresenterBase
    {
        private readonly CardPreviewModel _previewModel;
        private readonly ReadOnlyReactiveProperty<CardData> _pendingCard;
        private readonly CardDetailView _view;

        public BattleCardDetailPresenter(
            CardPreviewModel previewModel,
            ReadOnlyReactiveProperty<CardData> pendingCard,
            CardDetailView view)
        {
            _previewModel = previewModel;
            _pendingCard = pendingCard;
            _view = view;
        }

        protected override void OnInitialize()
        {
            _previewModel.Card.Subscribe(_ => Sync()).AddTo(Disposables);
            _previewModel.Owner.Subscribe(_ => Sync()).AddTo(Disposables);
            _pendingCard.Subscribe(_ => Sync()).AddTo(Disposables);
        }

        protected override void OnLocaleChanged()
        {
            Sync();
        }

        private void Sync()
        {
            var previewCard = _previewModel.Card.CurrentValue;
            var card = previewCard != null || _previewModel.Owner.CurrentValue != null ? previewCard : _pendingCard.CurrentValue;
            if (card == null)
            {
                _view.Hide();
            }
            else
            {
                _view.Show(card);
            }
        }
    }
}
