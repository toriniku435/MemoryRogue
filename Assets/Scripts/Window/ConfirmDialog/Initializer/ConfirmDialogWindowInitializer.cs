using UnityEngine;
using ToriStudio.WindowHosting;
using ToriStudio.MemoryRogue.Common.PackageImpl.WindowHosting;
using ToriStudio.MemoryRogue.Window.ConfirmDialog.Presenters;
using ToriStudio.MemoryRogue.Window.ConfirmDialog.Views;

namespace ToriStudio.MemoryRogue.Window.ConfirmDialog.Initializer
{
    /// <summary>
    /// 共用の確認ウインドウ（ConfirmDialog.prefab）のコンポジションルート。
    /// </summary>
    public sealed class ConfirmDialogWindowInitializer : WindowInitializerBase<ConfirmDialogInitData, ConfirmDialogPresenter>
    {
        [SerializeField] private ConfirmDialogView _view;

        protected override ConfirmDialogPresenter Initialize(ConfirmDialogInitData data)
        {
            return new ConfirmDialogPresenter(_view);
        }
    }
}
