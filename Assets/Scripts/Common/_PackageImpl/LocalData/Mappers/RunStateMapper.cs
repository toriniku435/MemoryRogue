using System;
using System.Collections.Generic;
using UnityEngine;
using ToriStudio.MemoryRogue.Common.MasterData;
using ToriStudio.MemoryRogue.Features.Cards;
using ToriStudio.MemoryRogue.Features.Run;

namespace ToriStudio.MemoryRogue.Common.PackageImpl.LocalData
{
    /// <summary>
    /// ラン（RunState）と保存する形（RunSaveData）の変換。RunStateRepository の部品。
    /// カードは ID で保存し、読むときに MasterDataManager から引き直す（名前を変えたカードは飛ばすだけで、読み込みは壊れない）。
    /// </summary>
    internal static class RunStateMapper
    {
        public static RunSaveData ToSaveData(RunState campaign)
        {
            return new RunSaveData
            {
                savedAt = DateTime.Now.ToString("o"),
                episodeIndex = campaign.Progress.EpisodeIndex,
                isEndless = campaign.RunMode.IsChallenge,
                endlessSeed = campaign.RunMode.ChallengeSeed,
                challengeType = campaign.RunMode.IsChallenge ? campaign.RunMode.Challenge.ToString() : "",
                challengeLayerCount = campaign.RunMode.ChallengeLayerCount,
                stageIndex = campaign.Progress.CurrentStageIndex,
                stageCount = campaign.StageCount,
                backupBoostCount = campaign.Progress.BackupBoostCount,
                tokens = campaign.Token.Tokens,
                maxHp = campaign.Unit.MaxHp,
                maxMemory = campaign.Unit.MaxMemory,
                deck = ToIds(campaign.Deck.Deck),
                decks = ToSavedDecks(campaign.Deck.Decks),
                activeDeckIndex = campaign.Deck.ActiveDeckIndex,
                ownedCards = ToIds(campaign.Deck.OwnedCards),
                purchasedSingles = ToIds(campaign.Deck.PurchasedSingles),
            };
        }

        // 見つからない ID（消した・名前を変えたカード）は飛ばす
        public static RunState ToRun(RunSaveData data, MasterDataManager masterData)
        {
            var campaign = new RunState { StageCount = data.stageCount };
            // 版 5 のエンドレスには challengeType が無いので、終わり無しとして戻す
            if (data.isEndless)
            {
                campaign.RunMode.StartChallenge(data.ChallengeType, data.challengeLayerCount, data.endlessSeed);
            }
            else
            {
                campaign.RunMode.StartCampaign();
            }
            campaign.Progress.Restore(data.stageIndex, data.backupBoostCount, data.episodeIndex);
            campaign.Token.Initialize(data.tokens);
            campaign.Unit.Initialize(data.maxHp, data.maxMemory);
            // 版 1 には purchasedSingles が無く（まだ何も買っていない扱い）、版 2 以前には decks が無い（deck を1番目のアクティブなデッキにする）
            var owned = FromIds(data.ownedCards, masterData);
            var singles = FromIds(data.purchasedSingles, masterData);
            if (data.decks == null || data.decks.Length == 0)
            {
                campaign.Deck.Initialize(FromIds(data.deck, masterData), owned, singles);
                return campaign;
            }

            var decks = new CardData[data.decks.Length][];
            for (int i = 0; i < decks.Length; i++)
            {
                decks[i] = FromIds(data.decks[i]?.cards, masterData);
            }
            campaign.Deck.Initialize(decks, data.activeDeckIndex, owned, singles);
            return campaign;
        }

        private static SavedDeck[] ToSavedDecks(IReadOnlyList<CardData[]> decks)
        {
            var saved = new SavedDeck[decks.Count];
            for (int i = 0; i < saved.Length; i++)
            {
                saved[i] = new SavedDeck { cards = ToIds(decks[i]) };
            }
            return saved;
        }

        private static string[] ToIds(IReadOnlyList<CardData> cards)
        {
            var ids = new List<string>(cards.Count);
            foreach (var card in cards)
            {
                if (card != null)
                {
                    ids.Add(card.Id);
                }
            }
            return ids.ToArray();
        }

        private static CardData[] FromIds(string[] ids, MasterDataManager masterData)
        {
            var cards = new List<CardData>();
            if (ids == null) return cards.ToArray();
            foreach (var id in ids)
            {
                if (masterData.TryFind<CardData>(id, out var card))
                {
                    cards.Add(card);
                }
                else
                {
                    Debug.LogWarning($"セーブデータのコマンド {id} が見つからないため飛ばします（CardCatalog を確認）");
                }
            }
            return cards.ToArray();
        }
    }
}
