using UnityEngine;
using ToriStudio.MemoryRogue.Features.Run.Campaign;
using ToriStudio.MemoryRogue.Features.Run.Challenge;

namespace ToriStudio.MemoryRogue.Features.Run
{
    /// <summary>
    /// 遊んでいるモードのルールを選ぶ。チャレンジはシードから階層ごとの中身を組み、ストーリーはエピソードのステージを並べる
    /// </summary>
    public static class RunRuleFactory
    {
        public static RunRuleModel Create(RunState run, RunBalance balance, EndlessBalance endlessBalance)
        {
            if (run.RunMode.IsChallenge)
            {
                if (endlessBalance == null)
                {
                    Debug.LogError("チャレンジを遊ぶのに EndlessBalance が渡されていません");
                }
                return new ChallengeRunRuleModel(
                    endlessBalance,
                    run.RunMode.ChallengeSeed,
                    run.RunMode.ChallengeLayerCount);
            }

            var campaign = ResolveCampaign(run, balance);
            return new CampaignRunRuleModel(campaign.CreateStages(), campaign.OpeningConversation);
        }

        // 遊んでいるエピソードのステージの並び。そのエピソードが無ければ（アセットの設定漏れ）エピソード1で遊ぶ
        private static CampaignData ResolveCampaign(RunState run, RunBalance balance)
        {
            int episode = run.Progress.EpisodeIndex;
            if (balance.HasEpisode(episode)) return balance.GetEpisode(episode);

            Debug.LogError($"{balance.name} にエピソード{episode + 1}のステージがありません。エピソード1のステージで遊びます");
            return balance.GetEpisode(0);
        }
    }
}
