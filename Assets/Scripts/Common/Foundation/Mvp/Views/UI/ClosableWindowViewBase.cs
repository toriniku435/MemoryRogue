using R3;
using UnityEngine;
using ToriStudio.MemoryRogue.Common.PackageImpl.SoundPlayback;

namespace ToriStudio.MemoryRogue.Common.Views
{
    /// <summary>
    /// 閉じるボタンと背面のクリックの両方で閉じられるウインドウの View の基底。閉じたいことを伝えるだけで、閉じるのは Presenter。
    /// どちらか一方しか無いもの、背面のクリックに別の意味があるものは WindowViewBase を使う。
    /// </summary>
    public abstract class ClosableWindowViewBase : WindowViewBase
    {
        [SerializeField] private ClickArea _backgroundArea;
        [SerializeField] private CommonButton _closeButton;
        [SerializeField] private CommonText _closeLabel;

        private readonly Subject<Unit> _closeRequested = new Subject<Unit>();
        public Observable<Unit> CloseRequested => _closeRequested;

        protected sealed override void OnInitialize()
        {
            _closeButton.RegisterClick(HandleClose);
            _backgroundArea.Clicked.Subscribe(_ => HandleBackgroundClicked());
            OnInitializeWindow();
        }

        protected virtual void OnInitializeWindow()
        {
        }

        protected void SetCloseText(string close)
        {
            _closeLabel.SetText(close);
        }

        public virtual void Open()
        {
            PlayOpen();
        }

        private void HandleClose()
        {
            if (IsOpen)
            {
                _closeRequested.OnNext(Unit.Default);
            }
        }

        // 背面のクリックはボタンと違って自分では鳴らないので、取り消しの音をここで鳴らす
        private void HandleBackgroundClicked()
        {
            if (!IsOpen) return;
            SePlayer.PlaySe(SeId.Cancel);
            _closeRequested.OnNext(Unit.Default);
        }
    }
}
