using System;
using ToriStudio.MemoryRogue.Features.Cards;
using ToriStudio.MemoryRogue.Features.Run;

namespace ToriStudio.MemoryRogue.MapScene.Windows
{
    /// <summary>
    /// マップのウインドウ（Windows）がほかのモジュールに頼むこと。ランの状態の書き戻しと中断は RunRule が持つので Func / Action で受け取る。
    /// 中身を埋めるのは Scope の MapModuleWiring。
    /// </summary>
    public sealed class MapWindowsConnections
    {
        // 全部踏破した後は null
        public Func<StagePlan> CurrentStage { get; }
        public Action<int, int, int> ApplyUnitUpgrade { get; }
        public Action<CardData[][], int> ApplyDeckSaved { get; }
        public Action<CardData[], CardData[], int> ApplyShopPurchase { get; }
        public Action Suspend { get; }

        public MapWindowsConnections(
            Func<StagePlan> currentStage,
            Action<int, int, int> applyUnitUpgrade,
            Action<CardData[][], int> applyDeckSaved,
            Action<CardData[], CardData[], int> applyShopPurchase,
            Action suspend)
        {
            CurrentStage = currentStage;
            ApplyUnitUpgrade = applyUnitUpgrade;
            ApplyDeckSaved = applyDeckSaved;
            ApplyShopPurchase = applyShopPurchase;
            Suspend = suspend;
        }
    }
}
