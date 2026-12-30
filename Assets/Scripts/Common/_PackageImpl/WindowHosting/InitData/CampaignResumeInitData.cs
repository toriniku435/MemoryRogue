using System;
using ToriStudio.WindowHosting;
using ToriStudio.MemoryRogue.Features.Run;

namespace ToriStudio.MemoryRogue.Common.PackageImpl.WindowHosting
{
    /// <summary>
    /// 中断したデータの「再開 / 破棄 / キャンセル」。開くときに、そのセーブデータを渡す。
    /// </summary>
    public sealed class CampaignResumeInitData : WindowInitData<CampaignResumeShowData>, ICatalogWindowData
    {
        public WindowId Id => WindowId.CampaignResume;

        public WindowHandler<ConfirmShowData> Confirm { get; }

        public Action<RunState> OnResume { get; }

        // 確かめた後
        public Action<RunState> OnDiscard { get; }

        public CampaignResumeInitData(
            WindowHandler<ConfirmShowData> confirm,
            Action<RunState> onResume,
            Action<RunState> onDiscard)
        {
            Confirm = confirm;
            OnResume = onResume;
            OnDiscard = onDiscard;
        }
    }
}
