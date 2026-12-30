using UnityEngine;
using ToriStudio.WindowHosting;
using ToriStudio.MemoryRogue.Common.PackageImpl.WindowHosting;
using ToriStudio.MemoryRogue.Window.CampaignResume.Presenters;
using ToriStudio.MemoryRogue.Window.CampaignResume.Views;

namespace ToriStudio.MemoryRogue.Window.CampaignResume.Initializer
{
    /// <summary>
    /// 中断したデータの「再開 / 破棄 / キャンセル」（CampaignResumeDialog.prefab）のコンポジションルート。Presenter を作るだけ。
    /// </summary>
    public sealed class CampaignResumeWindowInitializer : WindowInitializerBase<CampaignResumeInitData, CampaignResumePresenter>
    {
        [SerializeField] private CampaignResumeDialogView _view;

        protected override CampaignResumePresenter Initialize(CampaignResumeInitData data)
        {
            return new CampaignResumePresenter(_view, data.Confirm, data.OnResume, data.OnDiscard);
        }
    }
}
