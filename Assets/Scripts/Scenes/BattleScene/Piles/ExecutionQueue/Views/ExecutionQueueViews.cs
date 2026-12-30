using System;
using UnityEngine;
using ToriStudio.MemoryRogue.Foundation.Views;

namespace ToriStudio.MemoryRogue.BattleScene.Piles
{
    /// <summary>
    /// 実行リストと実行ボタンが使うシーンの View。ViewHolder の中で Inspector から設定する。
    /// </summary>
    [Serializable]
    public sealed class ExecutionQueueViews
    {
        [SerializeField] private Transform _queueParent;
        [SerializeField] private QueuedCardView _queuedCardViewPrefab;
        [SerializeField] private CommonButton _executeButton;
        [SerializeField] private CommonText _executeButtonLabel;

        public Transform QueueParent => _queueParent;
        public QueuedCardView QueuedCardViewPrefab => _queuedCardViewPrefab;
        public CommonButton ExecuteButton => _executeButton;
        public CommonText ExecuteButtonLabel => _executeButtonLabel;
    }
}
