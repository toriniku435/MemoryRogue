using System;
using ToriStudio.WindowHosting;
using ToriStudio.MemoryRogue.Features.Run;

namespace ToriStudio.MemoryRogue.Common.PackageImpl.WindowHosting
{
    /// <summary>
    /// 報酬ウインドウを開くときに渡すもの。
    /// </summary>
    public sealed class StageRewardShowData : WindowShowData
    {
        public StageReward Reward { get; }

        // どの階層か、上乗せの割合など
        public string Detail { get; }

        // 数え上げの行き先
        public int TotalAfter { get; }

        // ウインドウは閉じ始めている
        public Action OnClaimed { get; }

        public StageRewardShowData(StageReward reward, string detail, int totalAfter, Action onClaimed)
        {
            Reward = reward;
            Detail = detail;
            TotalAfter = totalAfter;
            OnClaimed = onClaimed;
        }
    }
}
