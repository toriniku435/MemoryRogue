using System;
using R3;
using ToriStudio.MemoryRogue.Features.Battle;
using ToriStudio.MemoryRogue.Features.Cards;
using ToriStudio.MemoryRogue.Features.Units;

namespace ToriStudio.MemoryRogue.BattleScene.Units
{
    /// <summary>
    /// 対象を待つカードの対象をユニットから選ぶ: 選べるか（ハイライト・候補一覧）、候補一覧で選ぶ、戦場のユニットのクリック。
    /// 選べるかの判定はここだけで、選べた相手だけを知らせる（積むかは司令塔の BattleTargetingFlow が決める）。
    /// </summary>
    public sealed class BattleTargetSelectUseCase
    {
        private readonly ReadOnlyReactiveProperty<CardData> _pendingCard;
        private readonly Func<CardData, UnitStatusModel, bool> _canTarget;
        private readonly Action<UnitStatusModel> _onTargetChosen;
        private readonly PriorityTargetModel _priorityTarget;

        public BattleTargetSelectUseCase(
            ReadOnlyReactiveProperty<CardData> pendingCard,
            Func<CardData, UnitStatusModel, bool> canTarget,
            Action<UnitStatusModel> onTargetChosen,
            PriorityTargetModel priorityTarget)
        {
            _pendingCard = pendingCard;
            _canTarget = canTarget;
            _onTargetChosen = onTargetChosen;
            _priorityTarget = priorityTarget;
        }

        // 選べるユニットのハイライトと実際の受け付けがずれないよう、判定の入口を1つにしてある
        public bool CanSelectTarget(UnitStatusModel target)
        {
            var cardData = _pendingCard.CurrentValue;
            return cardData != null && _canTarget.Invoke(cardData, target);
        }

        public void Pick(UnitStatusModel target)
        {
            TrySelect(target);
        }

        // 選べなければ優先ターゲットを切り替える。プレイヤーや倒れた敵は PriorityTargetModel が断るので、どのユニットもこれ1つで受けられる
        public void Click(UnitStatusModel unit)
        {
            if (TrySelect(unit)) return;
            _priorityTarget.Select(unit);
        }

        private bool TrySelect(UnitStatusModel target)
        {
            if (!CanSelectTarget(target)) return false;

            _onTargetChosen.Invoke(target);
            return true;
        }
    }
}
