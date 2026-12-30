using System.Collections.Generic;
using ToriStudio.MemoryRogue.Common.PackageImpl.LocalData;
using ToriStudio.MemoryRogue.Features.Run;
using ToriStudio.MemoryRogue.Features.Run.Challenge;
using ToriStudio.MemoryRogue.Features.Units;

namespace ToriStudio.MemoryRogue.TitleScene.Helpers
{
    /// <summary>
    /// エネミーコレクションで「出会ったことがある」とする敵の ID を決める。戦った敵の記録に、記録を始める前のデータから分かる分
    /// （クリアしたエピソード、中断したストーリーの突破したステージ、中断したチャレンジの突破した階層）を足す。
    /// 負けたステージはどこかが残っていないので、そこは記録に任せる。
    /// </summary>
    public static class EnemyDiscoveryHelper
    {
        public static HashSet<string> Resolve(
            CampaignClearData clearData,
            RunState campaign,
            RunState endless,
            RunBalance balance,
            EndlessBalance endlessBalance)
        {
            var ids = new HashSet<string>();
            if (clearData != null)
            {
                foreach (var id in clearData.discoveredEnemies ?? new List<string>())
                {
                    if (!string.IsNullOrEmpty(id))
                    {
                        ids.Add(id);
                    }
                }
                foreach (var record in clearData.clears ?? new List<CampaignClearRecord>())
                {
                    if (record != null)
                    {
                        AddEpisode(ids, balance, record.episodeIndex, int.MaxValue);
                    }
                }
            }

            if (campaign != null)
            {
                AddEpisode(ids, balance, campaign.Progress.EpisodeIndex, campaign.Progress.CurrentStageIndex);
            }

            if (endless != null && endlessBalance != null)
            {
                for (int index = 0; index < endless.Progress.CurrentStageIndex; index++)
                {
                    AddEnemies(ids, endlessBalance.CreateStage(endless.RunMode.ChallengeSeed, index).Enemies);
                }
            }
            return ids;
        }

        private static void AddEpisode(HashSet<string> ids, RunBalance balance, int episodeIndex, int stageCount)
        {
            var episode = balance != null ? balance.GetEpisode(episodeIndex) : null;
            if (episode == null) return;
            var stages = episode.CreateStages();
            for (int i = 0; i < stages.Count && i < stageCount; i++)
            {
                AddEnemies(ids, stages[i].CreateEnemyLineup());
            }
        }

        private static void AddEnemies(HashSet<string> ids, IEnumerable<EnemyData> enemies)
        {
            foreach (var enemy in enemies)
            {
                if (enemy != null && !string.IsNullOrEmpty(enemy.Id))
                {
                    ids.Add(enemy.Id);
                }
            }
        }
    }
}
