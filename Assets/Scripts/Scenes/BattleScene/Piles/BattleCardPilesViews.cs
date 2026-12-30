using System;
using UnityEngine;

namespace ToriStudio.MemoryRogue.BattleScene.Piles
{
    /// <summary>
    /// カードの置き場（手札・実行リスト・山）の View の束。ViewHolder が持つ Piles の View はこれ1つだけで、
    /// 中のまとまりはそれぞれのフォルダにあり、モジュールの外からは名前を出さない
    /// </summary>
    [Serializable]
    public sealed class BattleCardPilesViews
    {
        [SerializeField] private HandViews _hand;
        [SerializeField] private ExecutionQueueViews _executionQueue;
        [SerializeField] private PileViews _piles;

        public HandViews Hand => _hand;
        public ExecutionQueueViews ExecutionQueue => _executionQueue;
        public PileViews Piles => _piles;
    }
}
