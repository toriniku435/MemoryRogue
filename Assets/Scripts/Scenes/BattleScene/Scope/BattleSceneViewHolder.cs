using System;
using UnityEngine;
using ToriStudio.Framework2D.VContainer;
using ToriStudio.MemoryRogue.BattleScene.Monitor;
using ToriStudio.MemoryRogue.BattleScene.Piles;
using ToriStudio.MemoryRogue.BattleScene.Units;
using ToriStudio.MemoryRogue.BattleScene.Windows;

namespace ToriStudio.MemoryRogue.BattleScene.Scope
{
    /// <summary>
    /// 戦闘のシーンに置いた View を、モジュールごとのまとまり（1モジュールに1つ）で持つ。
    /// スコープが各窓口にそのまとまりだけを渡す。
    /// </summary>
    [Serializable]
    public sealed class BattleSceneViewHolder : ViewHolderBase
    {
        [SerializeField] private BattleCardPilesViews _cardPiles;
        [SerializeField] private UnitViews _units;
        [SerializeField] private MonitorViews _monitor;
        [SerializeField] private BattleWindowViews _windows;

        public BattleCardPilesViews CardPilesViews => _cardPiles;
        public UnitViews UnitViews => _units;
        public MonitorViews MonitorViews => _monitor;
        public BattleWindowViews WindowViews => _windows;
    }
}
