using ToriStudio.MemoryRogue.Features.Run.Campaign;
using ToriStudio.MemoryRogue.Foundation.Sound;

namespace ToriStudio.MemoryRogue.PackageImpl.SceneTransition
{
    /// <summary>
    /// エンディングの開始条件。成績はマップで確定済みで、ルートの分岐はこれの Route を見るだけ。
    /// 読み終えたら同じ結果をリザルトへ渡す。
    /// </summary>
    public sealed class EndingSceneTransitionData : GameSceneTransitionData
    {
        public CampaignResult Result { get; }

        public EndingSceneTransitionData(CampaignResult result)
            : base(SceneName.Ending, BgmId.Title)
        {
            Result = result;
        }
    }
}
