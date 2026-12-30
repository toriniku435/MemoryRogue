using UnityEngine;
using ToriStudio.MemoryRogue.Features.Run;
using ToriStudio.MemoryRogue.Features.Run.Campaign;
using ToriStudio.MemoryRogue.Features.Run.Challenge;

namespace ToriStudio.MemoryRogue.Common.PackageImpl.SceneTransition
{
    /// <summary>
    /// リザルトを単体で再生したときのデータ。ストーリーの成績か、チャレンジの結果（記録は書かない）を選べる。
    /// </summary>
    [CreateAssetMenu(menuName = "Standalone Scene Data/Result", fileName = "ResultStandaloneData")]
    public sealed class ResultStandaloneData : StandaloneSceneDataBase<ResultSceneTransitionDataBase>
    {
        [Header("ストーリー")]
        [SerializeField][Min(0)] private int _remainingTokens = 1500;
        [SerializeField][Min(0)] private int _backupBoostCount;
        // ランクの閾値
        [SerializeField] private RunBalance _balance;

        [Header("チャレンジ")]
        [SerializeField] private bool _isChallenge;
        [SerializeField] private ChallengeType _challenge = ChallengeType.Endless;
        [SerializeField][Min(1)] private int _reachedLayer = 23;
        [SerializeField] private bool _cleared;

        public override string SceneName => SceneTransition.SceneName.Result;

        protected override ResultSceneTransitionDataBase CreateData()
        {
            if (_isChallenge)
            {
                return new ChallengeResultTransitionData(_challenge, _reachedLayer, _cleared, 0);
            }
            return new ResultSceneTransitionData(CampaignResultCalculator.Calculate(
                _remainingTokens,
                _backupBoostCount,
                _balance.CreateScoreRule()));
        }
    }
}
