using System;
using System.Collections.Generic;
using UnityEngine;

namespace ToriStudio.MemoryRogue.BattleScene.Units
{
    /// <summary>
    /// プレイヤーと敵のユニット、対象の候補一覧の View。ViewHolder の中で Inspector から設定し、BattleUnitsFacade に渡す。
    /// </summary>
    [Serializable]
    public sealed class UnitViews
    {
        [SerializeField] private BattleUnitStatusView _playerStatusView;
        // この並びが敵の行動順と EnemyData の割り当て順になる
        [SerializeField] private BattleUnitStatusView[] _enemyStatusViews;
        [SerializeField] private BattleTargetPickerView _targetPicker;

        public BattleUnitStatusView PlayerStatusView => _playerStatusView;
        public IReadOnlyList<BattleUnitStatusView> EnemyStatusViews => _enemyStatusViews;
        public BattleTargetPickerView TargetPicker => _targetPicker;
    }
}
