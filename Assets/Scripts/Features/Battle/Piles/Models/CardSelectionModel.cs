using System;
using R3;
using ToriStudio.MemoryRogue.Features.Cards;
using ToriStudio.MemoryRogue.Features.Units;

namespace ToriStudio.MemoryRogue.Features.Battle
{
    /// <summary>
    /// 対象が決まった後に、パージする手札を手札から選んでいる途中の状態。対象を待つ間の状態は画面が持つ。
    /// 決定の要求もここを通すので、パネルの決定ボタンと実行ボタンのどちらからでも同じ流れになる。
    /// 選択を積む・取り消す判断は持たない（BattleCardQueueUseCase と手札の Presenter）。
    /// </summary>
    public sealed class CardSelectionModel
    {
        // 同じカードが複数あるとき、押された1枚を抜くため。分からなければ -1
        public int PendingHandIndex { get; private set; } = -1;

        private readonly ReactiveProperty<PurgeChoice> _purgeChoice = new ReactiveProperty<PurgeChoice>();
        public ReadOnlyReactiveProperty<PurgeChoice> PurgeChoice => _purgeChoice;

        public bool IsChoosingPurge => _purgeChoice.Value != null;

        private readonly ReactiveProperty<int> _purgeChosenCount = new ReactiveProperty<int>();
        public ReadOnlyReactiveProperty<int> PurgeChosenCount => _purgeChosenCount;

        public bool CanConfirmPurge => IsChoosingPurge && _purgeChosenCount.Value > 0;

        // 選んでいる手札を知っている手札の Presenter が受けて積む
        private readonly Subject<Unit> _purgeConfirmRequested = new Subject<Unit>();
        public Observable<Unit> PurgeConfirmRequested => _purgeConfirmRequested;

        public void BeginPurgeChoice(CardData card, UnitStatusModel target, int capacity, int handIndex = -1)
        {
            PendingHandIndex = handIndex;
            _purgeChosenCount.Value = 0;
            _purgeChoice.Value = new PurgeChoice(card, target, capacity);
        }

        public void SetPurgeChosenCount(int count)
        {
            if (!IsChoosingPurge) return;
            _purgeChosenCount.Value = Math.Max(0, count);
        }

        public bool RequestPurgeConfirm()
        {
            if (!CanConfirmPurge) return false;
            _purgeConfirmRequested.OnNext(Unit.Default);
            return true;
        }

        public void Clear()
        {
            if (_purgeChoice.Value == null) return;

            _purgeChosenCount.Value = 0;
            _purgeChoice.Value = null;
        }
    }
}
