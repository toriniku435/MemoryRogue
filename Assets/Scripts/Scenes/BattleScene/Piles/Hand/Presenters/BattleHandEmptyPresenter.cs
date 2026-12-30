using R3;
using ToriStudio.Framework2D.VContainer;
using ToriStudio.MemoryRogue.Features.Battle;
using ToriStudio.MemoryRogue.Features.Statuses;
using ToriStudio.MemoryRogue.Features.Units;
using ToriStudio.MemoryRogue.Foundation.Localization;

namespace ToriStudio.MemoryRogue.BattleScene.Piles
{
    /// <summary>
    /// 手札が空で何も積んでいないまま積める間に、手札の場所へ理由とすべきことを出すかを決める。
    /// 積んだ結果として空になったときは、理由が画面に見えているので出さない。
    /// </summary>
    public sealed class BattleHandEmptyPresenter : PresenterBase
    {
        private readonly BattleHandEmptyView _view;
        private readonly CardPileModel _hand;
        private readonly ExecutionQueueModel _queueModel;
        private readonly ReadOnlyReactiveProperty<bool> _isInputOpen;
        private readonly UnitStatusModel _playerStatus;

        public BattleHandEmptyPresenter(
            BattleHandEmptyView view,
            CardPileModel hand,
            ExecutionQueueModel queueModel,
            ReadOnlyReactiveProperty<bool> isInputOpen,
            UnitStatusModel playerStatus)
        {
            _view = view;
            _hand = hand;
            _queueModel = queueModel;
            _isInputOpen = isInputOpen;
            _playerStatus = playerStatus;
        }

        protected override void OnInitialize()
        {
            _hand.CardAdded.Subscribe(_ => Refresh()).AddTo(Disposables);
            _hand.CardRemoved.Subscribe(_ => Refresh()).AddTo(Disposables);
            _hand.Cleared.Subscribe(_ => Refresh()).AddTo(Disposables);
            _playerStatus.StatusEffects.Changed.Subscribe(_ => Refresh()).AddTo(Disposables);
            _queueModel.Changed.Subscribe(_ => Refresh()).AddTo(Disposables);
            _isInputOpen.Subscribe(_ => Refresh()).AddTo(Disposables);
        }

        protected override void OnLocaleChanged()
        {
            Refresh();
        }

        private void Refresh()
        {
            bool empty = _isInputOpen.CurrentValue && _hand.Count == 0 && _queueModel.Count == 0;
            if (!empty)
            {
                _view.Hide();
                return;
            }

            bool locked = false;
            foreach (var effect in _playerStatus.StatusEffects)
            {
                if (effect is BufferLockStatusEffect)
                {
                    locked = true;
                }
            }
            _view.Show(
                LocalizationHelper.GetUiText(locked ? UiTextKey.HandEmptyLocked : UiTextKey.HandEmpty),
                LocalizationHelper.GetUiText(UiTextKey.HandEmptyHint));
        }
    }
}
