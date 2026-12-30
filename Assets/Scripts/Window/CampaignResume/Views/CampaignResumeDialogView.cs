using R3;
using UnityEngine;
using ToriStudio.MemoryRogue.Common.PackageImpl.SoundPlayback;
using ToriStudio.MemoryRogue.Common.Views;

namespace ToriStudio.MemoryRogue.Window.CampaignResume.Views
{
    /// <summary>
    /// 中断したランがあるときに出す3択のウインドウ（CampaignResumeDialog.prefab）。背面のクリックはキャンセルと同じ扱い。
    /// 押されたことを伝えるだけで、何をするかは Presenter が決める。
    /// </summary>
    public sealed class CampaignResumeDialogView : WindowViewBase
    {
        [SerializeField] private ClickArea _backgroundArea;
        [SerializeField] private CommonText _messageText;
        [SerializeField] private CommonText _detailText;
        [SerializeField] private CommonButton _resumeButton;
        [SerializeField] private CommonText _resumeLabel;
        [SerializeField] private CommonButton _discardButton;
        [SerializeField] private CommonText _discardLabel;
        [SerializeField] private CommonButton _cancelButton;
        [SerializeField] private CommonText _cancelLabel;

        private readonly Subject<Unit> _resumeClicked = new Subject<Unit>();
        public Observable<Unit> ResumeClicked => _resumeClicked;

        private readonly Subject<Unit> _discardClicked = new Subject<Unit>();
        public Observable<Unit> DiscardClicked => _discardClicked;

        private readonly Subject<Unit> _cancelRequested = new Subject<Unit>();
        public Observable<Unit> CancelRequested => _cancelRequested;

        protected override void OnInitialize()
        {
            _resumeButton.RegisterClick(HandleResume);
            _discardButton.RegisterClick(HandleDiscard);
            _cancelButton.RegisterClick(HandleCancel);
            _backgroundArea.Clicked.Subscribe(_ => HandleBackgroundClicked());
        }

        public void SetTexts(string message, string resume, string discard, string cancel)
        {
            _messageText.SetText(message);
            _resumeLabel.SetText(resume);
            _discardLabel.SetText(discard);
            _cancelLabel.SetText(cancel);
        }

        public void Open(string detail)
        {
            _detailText.SetText(detail);
            PlayOpen();
        }

        // 閉じる途中の二度押しは伝えない
        private void HandleResume()
        {
            if (IsOpen)
            {
                _resumeClicked.OnNext(Unit.Default);
            }
        }

        private void HandleDiscard()
        {
            if (IsOpen)
            {
                _discardClicked.OnNext(Unit.Default);
            }
        }

        private void HandleCancel()
        {
            if (IsOpen)
            {
                _cancelRequested.OnNext(Unit.Default);
            }
        }

        // 背面のクリックはボタンと違って自分では鳴らないので、取り消しの音をここで鳴らす
        private void HandleBackgroundClicked()
        {
            if (IsOpen)
            {
                SePlayer.PlaySe(SeId.Cancel);
            }
            HandleCancel();
        }
    }
}
