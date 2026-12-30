using ToriStudio.WindowHosting;
using ToriStudio.MemoryRogue.Features.Run;

namespace ToriStudio.MemoryRogue.Common.PackageImpl.WindowHosting
{
    /// <summary>
    /// 中断したデータの「再開 / 破棄 / キャンセル」を開くときに渡すもの。
    /// </summary>
    public sealed class CampaignResumeShowData : WindowShowData
    {
        public RunState SaveData { get; }

        public CampaignResumeShowData(RunState saveData)
        {
            SaveData = saveData;
        }
    }
}
