using System;
using UnityEngine;

namespace ToriStudio.MemoryRogue.MapScene.Route
{
    /// <summary>
    /// マップの経路（Route）の窓口。部屋と経路、接続開始、報酬の受け取りと移動の演出を受け持つ MapPresenter を組み立て、
    /// 外（Entry・チュートリアル）が要るものだけを中継する。ほかの窓口は知らず、つなぐのは Scope。
    /// MapPresenter はルールとウインドウが要るので、Connect で受け取ってから作る。
    /// </summary>
    public sealed class MapRouteFacade : IDisposable
    {
        private readonly MapRouteContext _context;

        private MapPresenter _presenter;

        public RectTransform CurrentCellTransform => _presenter.CurrentCellTransform;

        public MapRouteFacade(MapRouteContext context)
        {
            _context = context;
        }

        public void Connect(MapRouteConnections connections)
        {
            _presenter = new MapPresenter(_context, connections);
        }

        // 着いたときの反映の後、ウインドウを作った後に呼ぶ
        public void Initialize() => _presenter.Initialize();

        public void Dispose() => _presenter?.Dispose();

        // 画面が見えたら呼ぶ
        public void Begin() => _presenter.Begin();

        // 勝ったステージの会話を読み終えたら呼ぶ
        public void ShowReward() => _presenter.ShowReward();
    }
}
