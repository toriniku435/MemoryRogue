using System;
using R3;
using ToriStudio.MemoryRogue.Features.Battle;
using ToriStudio.MemoryRogue.Foundation.Localization;

namespace ToriStudio.MemoryRogue.BattleScene.Piles
{
    /// <summary>
    /// カードの山1つ（山札・捨て札・パージ）の枚数とラベルを出し、クリックを知らせる。中身の一覧を開くのはシーンのウインドウ。
    /// </summary>
    public sealed class CardPileCountPresenter : CardPilePresenterBase
    {
        private readonly CardPileCountView _countView;
        private readonly UiTextKey _labelKey;
        private readonly Action _onClicked;

        // 中身を見せない山は onClicked を渡さない（押しても音も鳴らない）
        public CardPileCountPresenter(
            CardPileModel cardPileModel,
            CardPileCountView countView,
            UiTextKey labelKey,
            Action onClicked = null)
            : base(cardPileModel)
        {
            _countView = countView;
            _labelKey = labelKey;
            _onClicked = onClicked;
        }

        protected override void OnInitialize()
        {
            base.OnInitialize();
            if (_onClicked != null)
            {
                _countView.SetClickable(true);
                _countView.Clicked.Subscribe(_ => _onClicked.Invoke()).AddTo(Disposables);
            }
        }

        protected override void Sync(CardPileModel cardPileModel)
        {
            _countView.SetLabel(LocalizationHelper.GetUiText(_labelKey));
            _countView.SetCount(cardPileModel.Count);
        }
    }
}
