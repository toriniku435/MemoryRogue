using R3;
using UnityEngine;
using ToriStudio.MemoryRogue.Common.PackageImpl.SoundPlayback;
using ToriStudio.MemoryRogue.Common.Views;

namespace ToriStudio.MemoryRogue.Window.ConfirmDialog.Views
{
    /// <summary>
    /// 「OK / キャンセル」の2択で確かめるウインドウ（ConfirmDialog.prefab）。押されたことを伝えるだけで、何をするかは Presenter。
    /// 背面のクリックはふつうキャンセルと同じ扱い（尋ねる側が切れる）。常に表示されている親に付け、開閉するのは子の _dialog だけ。
    /// </summary>
    public sealed class ConfirmDialogView : WindowViewBase
    {
        [SerializeField] private ClickArea _backgroundArea;
        [SerializeField] private CommonText _messageText;
        // 空なら出さない
        [SerializeField] private CommonText _detailText;
        [SerializeField] private CommonButton _okButton;
        [SerializeField] private CommonText _okLabel;
        [SerializeField] private CommonButton _cancelButton;
        [SerializeField] private CommonText _cancelLabel;

        private bool _cancelOnBackground = true;

        private readonly Subject<Unit> _okClicked = new Subject<Unit>();
        public Observable<Unit> OkClicked => _okClicked;

        private readonly Subject<Unit> _cancelRequested = new Subject<Unit>();
        public Observable<Unit> CancelRequested => _cancelRequested;

        protected override void OnInitialize()
        {
            _okButton.RegisterClick(HandleOk);
            _cancelButton.RegisterClick(HandleCancel);
            _backgroundArea.Clicked.Subscribe(_ => HandleBackgroundClicked());
        }

        // false なら背面のクリックでは閉じない（音も鳴らさない）
        public void Open(
            string message,
            string detail,
            string okLabel,
            string cancelLabel,
            bool cancelOnBackground = true)
        {
            _cancelOnBackground = cancelOnBackground;
            _messageText.SetText(message);
            _detailText.SetText(detail);
            _detailText.gameObject.SetActive(!string.IsNullOrEmpty(detail));
            _okLabel.SetText(okLabel);
            _cancelLabel.SetText(cancelLabel);
            PlayOpen();
        }

        // 閉じる途中の二度押しは伝えない
        private void HandleOk()
        {
            if (IsOpen)
            {
                _okClicked.OnNext(Unit.Default);
            }
        }

        // 背面のクリックはボタンと違って自分では鳴らないので、取り消しの音をここで鳴らす
        private void HandleBackgroundClicked()
        {
            if (!_cancelOnBackground) return;
            if (IsOpen)
            {
                SePlayer.PlaySe(SeId.Cancel);
            }
            HandleCancel();
        }

        private void HandleCancel()
        {
            if (IsOpen)
            {
                _cancelRequested.OnNext(Unit.Default);
            }
        }
    }
}
