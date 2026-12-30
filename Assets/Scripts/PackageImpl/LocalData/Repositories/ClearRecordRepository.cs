using System;
using System.Collections.Generic;
using UnityEngine;
using ToriStudio.LocalData;
using ToriStudio.MemoryRogue.Features.Cards;
using ToriStudio.MemoryRogue.Features.Run.Campaign;
using ToriStudio.MemoryRogue.Features.Run.Challenge;
using ToriStudio.MemoryRogue.Features.Run.Records;
using ToriStudio.MemoryRogue.Features.Units;

namespace ToriStudio.MemoryRogue.PackageImpl.LocalData
{
    /// <summary>
    /// クリア記録（ClearRecords）を clear.sav に置く。記録したら、増えたものがあるときだけ書き出す。
    /// 何をどう記録するかは ClearRecords が、保存する形は ClearRecordMapper が決める。中断データを消しても消えない。
    /// </summary>
    public sealed class ClearRecordRepository : SingleLocalDataRepository<ClearRecords>
    {
        public const string FileName = "clear.sav";

        public ClearRecordRepository(ISaveStore store) : base(FileName, store)
        {
        }

        protected override ClearRecords CreateDefault()
        {
            return new ClearRecords();
        }

        protected override string Serialize(ClearRecords data)
        {
            return JsonUtility.ToJson(ClearRecordMapper.ToSaveData(data));
        }

        protected override bool TryDeserialize(string text, out ClearRecords data)
        {
            data = null;
            if (!LocalDataJson.TryFromJson(text, Key, out ClearSaveData saved)) return false;
            data = ClearRecordMapper.ToRecords(saved);
            return true;
        }

        public void RecordClear(CampaignResult result, int episodeIndex, IEnumerable<CardData> ownedCards)
        {
            Data.RecordClear(result, episodeIndex, ownedCards, DateTime.Now);
            Save();
        }

        public ChallengeResult RecordChallenge(
            ChallengeType challenge,
            int reachedLayer,
            bool isCleared,
            IEnumerable<CardData> ownedCards)
        {
            var result = Data.RecordChallenge(challenge, reachedLayer, isCleared, ownedCards);
            Save();
            return result;
        }

        public void RecordDiscoveredCards(IEnumerable<CardData> cards)
        {
            if (Data.DiscoverCards(cards))
            {
                Save();
            }
        }

        public void RecordDiscoveredEnemies(IEnumerable<EnemyData> enemies)
        {
            if (Data.DiscoverEnemies(enemies))
            {
                Save();
            }
        }
    }
}
