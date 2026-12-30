using UnityEngine;
using ToriStudio.LocalData;

namespace ToriStudio.MemoryRogue.MapScene.Route
{
    /// <summary>
    /// マップの経路（Route）の窓口を作るのに要る、ほかのモジュールに頼らないもの。MapRouteFacade のコンストラクタに渡す。
    /// ルール・着いたときの状況・ウインドウは MapRouteConnections で、Connect のときに受け取る。
    /// </summary>
    public sealed class MapRouteContext
    {
        public RouteViews Views { get; }
        // null ならシーンに置いた絵のまま
        public Sprite PlayerPortrait { get; }
        public LocalDataFacade LocalData { get; }

        public MapRouteContext(RouteViews views, Sprite playerPortrait, LocalDataFacade localData)
        {
            Views = views;
            PlayerPortrait = playerPortrait;
            LocalData = localData;
        }
    }
}
