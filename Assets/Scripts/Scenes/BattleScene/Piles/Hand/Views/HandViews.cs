using System;
using UnityEngine;
using ToriStudio.MemoryRogue.Foundation.Views;

namespace ToriStudio.MemoryRogue.BattleScene.Piles
{
    /// <summary>
    /// 手札（手札）が使うシーンの View。ViewHolder の中で Inspector から設定する。
    /// </summary>
    [Serializable]
    public sealed class HandViews
    {
        [SerializeField] private Transform _handParent;
        [SerializeField] private BattleCardView _cardViewPrefab;
        [SerializeField] private CommonText _handLabel;
        [SerializeField] private BattleHandEmptyView _handEmptyView;
        [SerializeField] private BattlePurgePickerView _purgePicker;
        [SerializeField] private BattleCancelAreaView _cancelArea;

        public Transform HandParent => _handParent;
        public BattleCardView CardViewPrefab => _cardViewPrefab;
        public CommonText HandLabel => _handLabel;
        public BattleHandEmptyView HandEmptyView => _handEmptyView;
        public BattlePurgePickerView PurgePicker => _purgePicker;
        public BattleCancelAreaView CancelArea => _cancelArea;
    }
}
