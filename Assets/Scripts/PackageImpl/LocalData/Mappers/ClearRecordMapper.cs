using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using UnityEngine;
using ToriStudio.MemoryRogue.Features.Run.Campaign;
using ToriStudio.MemoryRogue.Features.Run.Challenge;
using ToriStudio.MemoryRogue.Features.Run.Records;

namespace ToriStudio.MemoryRogue.PackageImpl.LocalData
{
    /// <summary>
    /// クリア記録（ClearRecords）と保存する形（ClearSaveData）の変換。ClearRecordRepository の部品で、古い版の読み替えも持つ。
    /// 列挙は名前で保存するので、値の名前を変えるときは版を上げて読み替えを足すこと（足さないと、その記録のランクやチャレンジが読めなくなる）。
    /// </summary>
    internal static class ClearRecordMapper
    {
        private const string DateFormat = "o";

        public static ClearSaveData ToSaveData(ClearRecords records)
        {
            return new ClearSaveData
            {
                clears = records.Clears.Select(ToSaved).ToList(),
                challengeRecords = records.Challenges.Select(ToSaved).ToList(),
                discoveredCards = records.DiscoveredCardIds.ToList(),
                discoveredEnemies = records.DiscoveredEnemyIds.ToList(),
            };
        }

        public static ClearRecords ToRecords(ClearSaveData data)
        {
            return new ClearRecords(
                OrEmpty(data.clears).Where(clear => clear != null).Select(ToClear),
                ToChallenges(data),
                OrEmpty(data.discoveredCards),
                OrEmpty(data.discoveredEnemies));
        }

        private static SavedClear ToSaved(EpisodeClear clear)
        {
            return new SavedClear
            {
                clearedAt = clear.ClearedAt == default ? "" : clear.ClearedAt.ToString(DateFormat),
                episodeIndex = clear.EpisodeIndex,
                score = clear.Score,
                rank = clear.Rank?.ToString() ?? "",
                route = clear.Route?.ToString() ?? "",
                remainingTokens = clear.RemainingTokens,
                backupBoostCount = clear.BackupBoostCount,
            };
        }

        private static SavedChallenge ToSaved(ChallengeBest best)
        {
            return new SavedChallenge
            {
                type = best.Challenge.ToString(),
                bestLayer = best.BestLayer,
                cleared = best.IsCleared,
            };
        }

        private static EpisodeClear ToClear(SavedClear saved)
        {
            DateTime.TryParse(
                saved.clearedAt,
                CultureInfo.InvariantCulture,
                DateTimeStyles.RoundtripKind,
                out var clearedAt);
            return new EpisodeClear(
                clearedAt,
                saved.episodeIndex,
                saved.score,
                ParseOrNull<CampaignRank>(saved.rank),
                ParseOrNull<EndingRoute>(saved.route),
                saved.remainingTokens,
                saved.backupBoostCount);
        }

        private static List<ChallengeBest> ToChallenges(ClearSaveData data)
        {
            var challenges = new List<ChallengeBest>();
            foreach (var saved in OrEmpty(data.challengeRecords))
            {
                if (saved == null) continue;
                if (ParseOrNull<ChallengeType>(saved.type) is ChallengeType challenge)
                {
                    challenges.Add(new ChallengeBest(challenge, saved.bestLayer, saved.cleared));
                }
                else
                {
                    Debug.LogWarning($"クリア記録のチャレンジ {saved.type} が見つからないため飛ばします");
                }
            }
            // 版 5 以前のエンドレスの最高到達階層
            if (data.endlessBestLayer > 0 && !challenges.Exists(best => best.Challenge == ChallengeType.Endless))
            {
                challenges.Add(new ChallengeBest(ChallengeType.Endless, data.endlessBestLayer, false));
            }
            return challenges;
        }

        private static T? ParseOrNull<T>(string name) where T : struct, Enum
        {
            return Enum.TryParse(name, out T value) ? value : (T?)null;
        }

        private static IEnumerable<T> OrEmpty<T>(List<T> list)
        {
            return list ?? Enumerable.Empty<T>();
        }
    }
}
