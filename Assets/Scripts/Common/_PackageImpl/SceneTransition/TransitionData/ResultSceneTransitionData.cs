using ToriStudio.MemoryRogue.Features.Run.Campaign;

namespace ToriStudio.MemoryRogue.Common.PackageImpl.SceneTransition
{
    /// <summary>
    /// リザルトの開始条件。成績はマップで確定済みで、この画面は見せるだけ。
    /// </summary>
    public sealed class ResultSceneTransitionData : ResultSceneTransitionDataBase
    {
        public CampaignResult Result { get; }

        public ResultSceneTransitionData(CampaignResult result)
        {
            Result = result;
        }
    }
}
