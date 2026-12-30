using System;
using System.Collections.Generic;
using ToriStudio.MemoryRogue.Features.Cards;
using ToriStudio.MemoryRogue.Foundation.Specs;

namespace ToriStudio.MemoryRogue.Features.Units
{
    /// <summary>
    /// ボス用。残りHPがしきい値以上か未満かで、カードごとの重みを切り替える。召喚カード（_summonCard）は重みでは選ばず、
    /// 味方がいないときだけ、1ターン目か独りのまま _summonAfterAloneTurns ターン終えたあとに、最初の行動として使う。
    /// </summary>
    [SpecId("HpPhase", "HPで重みを切り替える（ボス用）")]
    public sealed class HpPhaseEnemyCardPicker : IEnemyCardPicker
    {
        /// <summary>カード1つと、HPが高いとき・低いときの重み。</summary>
        private readonly struct Entry
        {
            public readonly CardData Card;
            private readonly int _weightHigh;
            private readonly int _weightLow;

            public Entry(CardData card, int weightHigh, int weightLow)
            {
                Card = card;
                _weightHigh = weightHigh;
                _weightLow = weightLow;
            }

            public int WeightOf(bool isLow) => isLow ? _weightLow : _weightHigh;
        }

        private readonly int _thresholdPercent;
        private readonly int _summonAfterAloneTurns;
        private readonly CardData _summonCard;
        private readonly Entry[] _entries;
        private readonly System.Random _defaultRandom = new System.Random();

        // 召喚カードは重みでは選ばない
        private List<(CardData Card, int Weight)> CollectWeighted(
            IReadOnlyList<CardData> cards,
            bool isLow,
            out int total)
        {
            var weighted = new List<(CardData, int)>();
            total = 0;
            foreach (var entry in _entries)
            {
                if (entry.Card == null || entry.Card == _summonCard || !Contains(cards, entry.Card)) continue;
                int weight = entry.WeightOf(isLow);
                if (weight <= 0) continue;
                weighted.Add((entry.Card, weight));
                total += weight;
            }
            return weighted;
        }

        public HpPhaseEnemyCardPicker(
            [SpecInt("しきい値（残りHP%）", Min = 1, Max = 100, Default = 50)] int thresholdPercent,
            [SpecInt("独りで何ターン後に生成", Min = 1, Default = 3)] int summonAfterAloneTurns,
            [SpecAsset("生成カード")] CardData summonCard,
            [SpecRows("行動の重み", typeof(CardData), "HP以上", "HP未満")] IReadOnlyList<SpecRow> weights)
        {
            _thresholdPercent = thresholdPercent;
            _summonAfterAloneTurns = summonAfterAloneTurns;
            _summonCard = summonCard;
            _entries = new Entry[weights.Count];
            for (int i = 0; i < weights.Count; i++)
            {
                _entries[i] = new Entry(weights[i].Asset as CardData, weights[i].Values[0], weights[i].Values[1]);
            }
        }

        public IReadOnlyList<CardData> Pick(
            IReadOnlyList<CardData> cards,
            int minActionCount,
            int maxActionCount,
            EnemyPickContext context)
        {
            if (cards == null || cards.Count == 0 || maxActionCount <= 0)
            {
                return Array.Empty<CardData>();
            }

            var random = context.Random ?? _defaultRandom;
            int min = Math.Max(0, minActionCount);
            int actionCount = min >= maxActionCount ? maxActionCount : random.Next(min, maxActionCount + 1);
            if (actionCount <= 0)
            {
                return Array.Empty<CardData>();
            }

            var picked = new List<CardData>(actionCount);
            if (ShouldSummon(cards, context))
            {
                picked.Add(_summonCard);
            }

            bool isLow = context.HpPercent < _thresholdPercent;
            var weighted = CollectWeighted(cards, isLow, out int total);
            while (picked.Count < actionCount)
            {
                var card = total > 0 ? Draw(weighted, total, random) : PickFallback(cards, random);
                if (card == null) break;
                picked.Add(card);
            }
            return picked;
        }

        private bool ShouldSummon(IReadOnlyList<CardData> cards, EnemyPickContext context)
        {
            if (_summonCard == null || !Contains(cards, _summonCard)) return false;
            if (context.LivingAllyCount > 0) return false;
            return context.TurnNumber == 1 || context.TurnsAlone >= _summonAfterAloneTurns;
        }

        private CardData Draw(List<(CardData Card, int Weight)> weighted, int total, Random random)
        {
            int roll = random.Next(total);
            foreach (var (card, weight) in weighted)
            {
                if (roll < weight) return card;
                roll -= weight;
            }
            return weighted[weighted.Count - 1].Card;
        }

        // 設定し忘れでも行動はするよう、重みが1つも無いときは召喚カード以外から均等に選ぶ
        private CardData PickFallback(IReadOnlyList<CardData> cards, Random random)
        {
            var candidates = new List<CardData>();
            foreach (var card in cards)
            {
                if (card != null && card != _summonCard)
                {
                    candidates.Add(card);
                }
            }
            return candidates.Count == 0 ? null : candidates[random.Next(candidates.Count)];
        }

        private bool Contains(IReadOnlyList<CardData> cards, CardData card)
        {
            foreach (var c in cards)
            {
                if (c == card) return true;
            }
            return false;
        }
    }
}
