using UnityEngine;
using ToriStudio.Framework2D.VContainer;
using ToriStudio.MemoryRogue.Common.Localization;
using ToriStudio.MemoryRogue.Common.PackageImpl.LocalData;
using ToriStudio.MemoryRogue.Common.PackageImpl.WindowHosting;
using ToriStudio.MemoryRogue.Features.Run;

namespace ToriStudio.MemoryRogue.MapScene.Route
{
    /// <summary>
    /// マップの経路と接続開始ボタン、報酬ウインドウの受け取りと、前の部屋から今の部屋へ移る演出を受け持つ。
    /// 部屋の数と中身はルールが、座標は MapRouteLayout が、部屋と配線の出し入れは MapRouteRooms が決める。
    /// 報酬の反映は済んでいて、ここでは見せるだけ。
    /// </summary>
    public sealed class MapPresenter : PresenterBase
    {
        private readonly MapRouteContext _context;
        private readonly MapRouteConnections _connections;
        private readonly RouteViews _views;

        private MapRouteLayout _layout;
        private MapRouteRooms _rooms;

        // 移動の演出中だけ、見た目上の現在地を前の部屋に据え置く
        private int _displayedIndex;

        public RectTransform CurrentCellTransform => HasRooms ? _rooms.CellTransformOf(_layout.PlayerCellIndex(_displayedIndex)) : null;

        private RunState Run => _context.LocalData.Run();

        private bool HasRooms => _layout.HasRooms;

        private int? ArrivedFromIndex => _connections.RunRule.ArrivedFromIndex.Invoke();

        private StageReward Reward => _connections.RunRule.Reward.Invoke();

        private bool IsTravelPending => ArrivedFromIndex.HasValue && HasRooms;

        public MapPresenter(MapRouteContext context, MapRouteConnections connections)
        {
            _context = context;
            _connections = connections;
            _views = context.Views;
        }

        protected override void OnInitialize()
        {
            _views.StageStartButton.RegisterClick(HandleStageStart);
            _views.PlayerView.SetPortrait(_context.PlayerPortrait);

            _layout = new MapRouteLayout(
                ((RectTransform)_views.CellViewPrefab.transform).rect.width,
                _connections.RunRule.StageCount);
            _rooms = new MapRouteRooms(_views, _layout, _connections.RunRule.StageCount);
            if (!HasRooms)
            {
                Debug.LogError("ステージが1つも設定されていません。RunBalance のステージ（CampaignData）を確認してください");
            }

            int current = Run.Progress.CurrentStageIndex;
            _displayedIndex = IsTravelPending ? ArrivedFromIndex.Value : current;
            if (HasRooms)
            {
                _layout.SetOrigin(_layout.PlayerCellIndex(_displayedIndex));
            }
            Sync();
            if (HasRooms)
            {
                _views.PlayerView.PlaceAt(_layout.PlayerPosition(_layout.PlayerCellIndex(_displayedIndex)));
            }

            if (Reward == null)
            {
                _views.TokenCounter.SetValue(Run.Token.Tokens);
                return;
            }

            // 受け取る前の額から見せ、受け取ったら数え上げる
            _views.TokenCounter.SetValue(Run.Token.Tokens - Reward.Tokens);
            _views.StageStartButton.interactable = false;
        }

        protected override void OnDispose()
        {
        }

        protected override void OnLocaleChanged()
        {
            ApplyLabels();
        }

        // 会話を先に流すときは、読み終えてから ShowReward が呼ばれる
        public void Begin()
        {
            if (Reward == null)
            {
                PlayArrival();
            }
            else if (!_connections.RunRule.HoldsRewardForConversation.Invoke())
            {
                ShowReward();
            }
        }

        public void ShowReward()
        {
            if (Reward == null) return;
            _connections.ShowReward.Invoke(new StageRewardShowData(
                Reward,
                RewardDetailText(),
                Run.Token.Tokens,
                HandleRewardClaimed));
        }

        // 「LAYER 03 / 10  CLEAR  MINING +50%」
        private string RewardDetailText()
        {
            string layer = _connections.RunRule.LayerText.Invoke(ArrivedFromIndex ?? Run.Progress.CurrentStageIndex);
            string outcome = Reward.IsVictory ? "CLEAR" : "RETRY";
            string mining = Reward.BonusPercent > 0 ? $"  MINING +{Reward.BonusPercent}%" : "";
            return $"{layer}  {outcome}{mining}";
        }

        // ページをまたぐなら、パケットが飛んでいる間に経路を1ページ分流す
        private void PlayArrival()
        {
            int current = Run.Progress.CurrentStageIndex;
            if (!IsTravelPending)
            {
                _displayedIndex = current;
                Sync();
                return;
            }

            int fromCell = _layout.PlayerCellIndex(ArrivedFromIndex.Value);
            int toCell = _layout.PlayerCellIndex(current);
            int fromPage = MapRouteLayout.PageOf(fromCell);
            int toPage = MapRouteLayout.PageOf(toCell);

            _views.StageStartButton.interactable = false;
            _views.PlayerView.PlayTravel(
                _layout.PlayerPosition(fromCell),
                _layout.PlayerPosition(toCell),
                onArrived: () =>
                {
                    _displayedIndex = current;
                    Sync();
                },
                onDeparted: () =>
                {
                    if (fromPage == toPage) return;
                    _views.RouteScroll.PlayScroll(
                        _layout.PageOffset(fromPage),
                        _layout.PageOffset(toPage),
                        _views.PlayerView.TravelDuration);
                });
        }

        private void HandleRewardClaimed()
        {
            _views.TokenCounter.CountTo(Run.Token.Tokens);
            PlayArrival();
        }

        // 塗るのは見た目上の現在地（移動の演出中は前の部屋）
        private void Sync()
        {
            _rooms.Refresh(_displayedIndex);
            _views.StageStartButton.interactable = !_connections.RunRule.IsCompleted.Invoke(Run.Progress.CurrentStageIndex);
            _views.DepthLabel.SetText(_connections.RunRule.LayerText.Invoke(_displayedIndex));
            ApplyLabels();
        }

        private void ApplyLabels()
        {
            _views.StageStartLabel.SetText(LocalizationHelper.GetUiText(UiTextKey.StageStart));
            _views.TokenLabel.SetText(LocalizationHelper.GetUiText(UiTextKey.Tokens));
        }

        private void HandleStageStart()
        {
            _connections.ShowConfirm.Invoke(new ConfirmShowData(
                LocalizationHelper.GetUiText(UiTextKey.StageStartConfirm),
                _connections.RunRule.LayerText.Invoke(Run.Progress.CurrentStageIndex),
                LocalizationHelper.GetUiText(UiTextKey.Ok),
                LocalizationHelper.GetUiText(UiTextKey.Cancel),
                _connections.RunRule.StartStage));
        }
    }
}
