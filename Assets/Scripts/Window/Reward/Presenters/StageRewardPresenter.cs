using R3;
using ToriStudio.Framework2D.VContainer;
using ToriStudio.WindowHosting;
using ToriStudio.MemoryRogue.Common.Localization;
using ToriStudio.MemoryRogue.Common.PackageImpl.WindowHosting;
using ToriStudio.MemoryRogue.Window.Reward.Views;

namespace ToriStudio.MemoryRogue.Window.Reward.Presenters
{
    /// <summary>
    /// ステージの勝敗の後に出す報酬ウインドウ（勝てばクリア報酬、負ければバックアップブースト）を受け持つ。
    /// 受け取ったら閉じて OnClaimed を呼ぶだけで、その後の数え上げや移動はマップの仕事。
    /// </summary>
    public sealed class StageRewardPresenter : PresenterBase, IWindowPresenter<StageRewardShowData>
    {
        private readonly StageRewardView _view;
        private StageRewardShowData _request;

        public bool IsOpen => _view.IsOpen;

        public StageRewardPresenter(StageRewardView view)
        {
            _view = view;
        }

        protected override void OnInitialize()
        {
            _view.ClaimClicked.Subscribe(_ => HandleClaimed()).AddTo(Disposables);
        }

        protected override void OnLocaleChanged()
        {
            if (_request == null) return;
            ApplyTexts();
            _view.RefreshCard();
        }

        public void Open(StageRewardShowData request)
        {
            _request = request;
            ApplyTexts();
            _view.Open(request.Reward, request.Detail, request.TotalAfter);
        }

        public void Close()
        {
            _view.Close(onClosed: null);
        }

        public void HideImmediate()
        {
            _view.HideImmediate();
        }

        // 勝ったときは報酬らしく、負けたときは責めずに立て直しを促す文言にする
        private void ApplyTexts()
        {
            bool victory = _request.Reward.IsVictory;
            _view.SetTexts(
                LocalizationHelper.GetUiText(victory ? UiTextKey.VictoryRewardTitle : UiTextKey.DefeatRewardTitle),
                LocalizationHelper.GetUiText(victory ? UiTextKey.VictoryRewardMessage : UiTextKey.DefeatRewardMessage),
                LocalizationHelper.GetUiText(UiTextKey.Tokens),
                LocalizationHelper.GetUiText(victory ? UiTextKey.RewardClaim : UiTextKey.BackupAccept));
        }

        private void HandleClaimed()
        {
            Close();
            _request?.OnClaimed?.Invoke();
        }
    }
}
