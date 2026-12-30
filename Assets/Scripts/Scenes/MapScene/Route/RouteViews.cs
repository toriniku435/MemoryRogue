using System;
using UnityEngine;
using ToriStudio.MemoryRogue.Foundation.Views;

namespace ToriStudio.MemoryRogue.MapScene.Route
{
    /// <summary>
    /// 経路（部屋・配線・プレイヤー）と、その上下の表示（深さ・接続開始・トークン）。ViewHolder の中で Inspector から設定する。
    /// </summary>
    [Serializable]
    public sealed class RouteViews
    {
        // 配線は部屋より奥に描くので、部屋とは置き場所を分けてある
        [SerializeField] private Transform _linkParent;
        [SerializeField] private MapLinkView _linkViewPrefab;
        [SerializeField] private Transform _cellParent;
        [SerializeField] private MapCellView _cellViewPrefab;
        [SerializeField] private MapPlayerView _playerView;
        [SerializeField] private MapRouteScrollView _routeScroll;
        [SerializeField] private CommonText _depthLabel;
        [SerializeField] private CommonButton _stageStartButton;
        [SerializeField] private CommonText _stageStartLabel;
        [SerializeField] private CommonText _tokenLabel;
        // ウインドウ（ショップ・ユニット強化）も数え下げるので、スコープが型でも登録する
        [SerializeField] private TokenCounterView _tokenCounter;

        public Transform LinkParent => _linkParent;
        public MapLinkView LinkViewPrefab => _linkViewPrefab;
        public Transform CellParent => _cellParent;
        public MapCellView CellViewPrefab => _cellViewPrefab;
        public MapPlayerView PlayerView => _playerView;
        public MapRouteScrollView RouteScroll => _routeScroll;
        public CommonText DepthLabel => _depthLabel;
        public CommonButton StageStartButton => _stageStartButton;
        public CommonText StageStartLabel => _stageStartLabel;
        public CommonText TokenLabel => _tokenLabel;
        public TokenCounterView TokenCounter => _tokenCounter;
    }
}
