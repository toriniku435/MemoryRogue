using R3;
using ToriStudio.Framework2D.VContainer;
using ToriStudio.WindowHosting;
using ToriStudio.MemoryRogue.Common.Localization;
using ToriStudio.MemoryRogue.Common.PackageImpl.WindowHosting;
using ToriStudio.MemoryRogue.Window.Menu.Views;

namespace ToriStudio.MemoryRogue.Window.Menu.Presenters
{
    /// <summary>
    /// ボタンを縦に並べるウインドウを、渡された MenuWindowInitData のとおりに動かす。確認のある項目は共用の確認ウインドウで
    /// 尋ね、OK ならメニューを閉じてから実行する。確認の無い項目は、上にウインドウを重ねられるよう開いたまま実行する。
    /// </summary>
    public sealed class MenuWindowPresenter : PresenterBase, IWindowPresenter<EmptyShowData>
    {
        private readonly MenuWindowView _window;
        private readonly MenuWindowInitData _data;
        private readonly WindowHandler<ConfirmShowData> _confirm;

        public bool IsOpen => _window.IsOpen;

        public MenuWindowPresenter(MenuWindowView window, MenuWindowInitData data)
        {
            _window = window;
            _data = data;
            _confirm = data.Confirm;
        }

        protected override void OnInitialize()
        {
            _window.SetItemCount(_data.Items.Count);
            for (int i = 0; i < _data.Items.Count; i++)
            {
                _window.GetItem(i).SetDanger(_data.Items[i].Style == MenuItemStyle.Danger);
            }
            _window.ItemClicked.Subscribe(HandleItemClicked).AddTo(Disposables);
            _window.CloseRequested.Subscribe(_ => Close()).AddTo(Disposables);
            ApplyTexts();
        }

        protected override void OnLocaleChanged()
        {
            ApplyTexts();
        }

        public void HideImmediate()
        {
            _window.HideImmediate();
        }

        public void Open(EmptyShowData _)
        {
            if (_window.IsOpen) return;
            RefreshInteractable();
            _window.Open();
        }

        public void Close()
        {
            _window.Close();
        }

        private void ApplyTexts()
        {
            string title = LocalizationHelper.GetUiText(_data.Title);
            _window.SetTexts(title, LocalizationHelper.GetUiText(UiTextKey.Close));
            for (int i = 0; i < _data.Items.Count; i++)
            {
                _window.GetItem(i).SetLabel(LocalizationHelper.GetUiText(_data.Items[i].Label));
            }
        }

        private void RefreshInteractable()
        {
            for (int i = 0; i < _data.Items.Count; i++)
            {
                _window.GetItem(i).SetInteractable(_data.Items[i].CanPress());
            }
        }

        private void HandleItemClicked(int index)
        {
            var item = _data.Items[index];
            // 開いている間に押せなくなっていた（バトルの決着など）
            if (!item.CanPress())
            {
                RefreshInteractable();
                return;
            }

            if (item.Confirm == null || _confirm == null)
            {
                item.OnClicked.Invoke();
                return;
            }

            var confirm = item.Confirm;
            _confirm.Show(new ConfirmShowData(
                LocalizationHelper.GetUiText(confirm.Message),
                LocalizationHelper.GetUiText(confirm.Detail),
                LocalizationHelper.GetUiText(confirm.Ok),
                LocalizationHelper.GetUiText(confirm.Cancel),
                () =>
                {
                    Close();
                    // 確かめている間に押せなくなっていたら、何もしない（勝っていたのに負けにはしない）
                    if (item.CanPress())
                    {
                        item.OnClicked.Invoke();
                    }
                }));
        }
    }
}
