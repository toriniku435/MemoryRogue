using System;
using R3;
using UnityEngine;
using ToriStudio.MemoryRogue.Features.Cards;
using ToriStudio.MemoryRogue.Features.Units;

namespace ToriStudio.MemoryRogue.BattleScene.Units
{
    /// <summary>
    /// 戦場のユニット（Units）と、向け先の司令塔 BattleTargetingFlow とのやりとり: 対象を待つカードと候補一覧の目印を読み、選ばれた相手を知らせる。
    /// 中身は BattleTargetingFlow が作り、Scope の BattleModuleConnector が BattleUnitsFacade.Connect に渡す。
    /// 選べる相手かは Units が確かめてから知らせ、積むかは司令塔が決める。
    /// </summary>
    public sealed class BattleUnitsConnections
    {
        public ReadOnlyReactiveProperty<CardData> PendingCard { get; }
        public Func<RectTransform> PendingCardAnchor { get; }
        public Action<UnitStatusModel> OnTargetChosen { get; }
        public Action<bool> OnTargetPickerPointerOverChanged { get; }

        public BattleUnitsConnections(
            ReadOnlyReactiveProperty<CardData> pendingCard,
            Func<RectTransform> pendingCardAnchor,
            Action<UnitStatusModel> onTargetChosen,
            Action<bool> onTargetPickerPointerOverChanged)
        {
            PendingCard = pendingCard;
            PendingCardAnchor = pendingCardAnchor;
            OnTargetChosen = onTargetChosen;
            OnTargetPickerPointerOverChanged = onTargetPickerPointerOverChanged;
        }
    }
}
