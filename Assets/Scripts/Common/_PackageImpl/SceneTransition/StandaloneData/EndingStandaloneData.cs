using UnityEngine;
using ToriStudio.MemoryRogue.Features.Run;
using ToriStudio.MemoryRogue.Features.Run.Campaign;

namespace ToriStudio.MemoryRogue.Common.PackageImpl.SceneTransition
{
    /// <summary>
    /// エンディングを単体で再生したときのデータ。成績はキャンペーンと同じ規則で計算する。
    /// </summary>
    [CreateAssetMenu(menuName = "Standalone Scene Data/Ending", fileName = "EndingStandaloneData")]
    public sealed class EndingStandaloneData : StandaloneSceneDataBase<EndingSceneTransitionData>
    {
        [SerializeField][Min(0)] private int _remainingTokens = 1500;
        [SerializeField][Min(0)] private int _backupBoostCount;
        // ランクの閾値
        [SerializeField] private RunBalance _balance;

        public override string SceneName => SceneTransition.SceneName.Ending;

        protected override EndingSceneTransitionData CreateData()
        {
            return new EndingSceneTransitionData(CampaignResultCalculator.Calculate(
                _remainingTokens,
                _backupBoostCount,
                _balance.CreateScoreRule()));
        }
    }
}
