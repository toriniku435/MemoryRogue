using System;
using ToriStudio.MemoryRogue.Common.PackageImpl.WindowHosting;

namespace ToriStudio.MemoryRogue.MapScene.Route
{
    /// <summary>
    /// マップの経路（Route）とほかのモジュールのやりとり。項目の多い RunRule の分だけ束にし、ウインドウを開く分はそのまま持つ。
    /// 中身を埋めるのは Scope の MapModuleWiring。MapRouteFacade.Connect に渡す。
    /// </summary>
    public sealed class MapRouteConnections
    {
        public MapRouteRunRuleAccess RunRule { get; }
        public Action<ConfirmShowData> ShowConfirm { get; }
        public Action<StageRewardShowData> ShowReward { get; }

        public MapRouteConnections(
            MapRouteRunRuleAccess runRule,
            Action<ConfirmShowData> showConfirm,
            Action<StageRewardShowData> showReward)
        {
            RunRule = runRule;
            ShowConfirm = showConfirm;
            ShowReward = showReward;
        }
    }
}
