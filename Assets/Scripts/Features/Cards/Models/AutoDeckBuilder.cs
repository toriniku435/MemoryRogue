using System.Collections.Generic;
using System.Linq;

namespace ToriStudio.MemoryRogue.Features.Cards
{
    /// <summary>
    /// カードの役割。自動でデッキを組むときの枠分けに使う。
    /// </summary>
    public enum CardRole
    {
        // 攻撃・ウイルス
        Attack,
        // ブロック
        Defense,
        // 回復・強化・手札やメモリーの操作・妨害
        Support,
    }

    /// <summary>
    /// 自動でデッキを組むとき、同じ役割の中でどれから入れるか。
    /// </summary>
    public enum AutoDeckOrder
    {
        // レアリティが高い順、同じならコストが低い順
        RarityFirst,
        // コストが低い順、同じならレアリティが高い順
        CheapFirst,
    }

    /// <summary>
    /// 自動でデッキを組むときの決まり。役割ごとの枚数の合計がデッキの枚数になる。
    /// 枠のほかは組み方の癖（AutoDeckStyleData）を付けるためのもので、省けば枠と並び順だけで選ぶ。
    /// </summary>
    public sealed class AutoDeckRule
    {
        public int AttackCount { get; }
        public int DefenseCount { get; }
        public int SupportCount { get; }
        // 持っていれば先に入れるカード。2枚入れるなら2つ並べる
        public IReadOnlyList<CardData> CoreCards { get; }
        // 残りを埋めるとき、同じカードを何枚まで重ねるか。0 なら決めない
        public int MaxCopiesPerCard { get; }
        public AutoDeckOrder Order { get; }
        public int DeckSize => AttackCount + DefenseCount + SupportCount;

        // 呼び出し元から組み方が渡されなかったときの既定値。攻撃5：防御3：補助2
        public static AutoDeckRule Default
        {
            get
            {
                int attack = DeckRule.MaxDeckSize / 2;
                int defense = DeckRule.MaxDeckSize * 3 / 10;
                return new AutoDeckRule(attack, defense, DeckRule.MaxDeckSize - attack - defense);
            }
        }

        public AutoDeckRule(
            int attackCount,
            int defenseCount,
            int supportCount,
            IReadOnlyList<CardData> coreCards = null,
            int maxCopiesPerCard = 0,
            AutoDeckOrder order = AutoDeckOrder.RarityFirst)
        {
            AttackCount = System.Math.Max(0, attackCount);
            DefenseCount = System.Math.Max(0, defenseCount);
            SupportCount = System.Math.Max(0, supportCount);
            CoreCards = coreCards ?? new CardData[0];
            MaxCopiesPerCard = System.Math.Max(0, maxCopiesPerCard);
            Order = order;
        }

        public int CountOf(CardRole role)
        {
            switch (role)
            {
                case CardRole.Attack: return AttackCount;
                case CardRole.Defense: return DefenseCount;
                default: return SupportCount;
            }
        }
    }

    /// <summary>
    /// 所持カードから、戦えるデッキを自動で組む（ファーストビルド、おまかせ）。優先するカード → 役割ごとに枠の数まで → 埋めきれなかった分、の順に
    /// 良いものから入れる。「良いもの」は AutoDeckRule.Order の順で、それも同じなら所持に並んだ順。
    /// 組み合わせる相手が揃わないカード（回復反転の無いリペアパケット、欠けたエクスプロイトチェーン）は入れない。乱数は使わないので、同じ所持と決まりからは必ず同じデッキになる。
    /// </summary>
    public static class AutoDeckBuilder
    {
        // 攻撃かウイルスを1つでも持てば攻撃（攻撃と回復を併せ持つカードも攻撃）、そうでなくブロックを持てば防御、ほかは補助
        public static CardRole RoleOf(CardData card)
        {
            var effects = card != null ? card.Effects : null;
            if (effects == null) return CardRole.Support;

            if (effects.Any(effect => effect is AttackCardEffectBase || effect is PoisonCardEffectBase)) return CardRole.Attack;
            if (effects.Any(effect => effect is BlockCardEffectBase)) return CardRole.Defense;
            return CardRole.Support;
        }

        // 所持が足りなければ、デッキの枚数より少なくなる
        public static CardData[] Build(IReadOnlyList<CardData> owned, AutoDeckRule rule)
        {
            if (owned == null || rule == null) return new CardData[0];

            var candidates = Rank(owned, rule.Order);
            var deck = Fill(candidates, rule);
            // 外して空いた枠に、別の役に立たないカードが入ることがあるので、無くなるまで繰り返す
            while (true)
            {
                var isUseless = FindUseless(deck);
                if (isUseless == null) return deck;

                var others = candidates.Where(x => !isUseless.Invoke(x.card)).ToList();
                var rebuilt = Fill(others, rule);
                // ほかで枚数が揃わないなら、揃えるほうを取る
                if (rebuilt.Length < deck.Length) return deck;
                candidates = others;
                deck = rebuilt;
            }
        }

        // 組み合わせる相手がデッキに無く、入れても役に立たないカードの見分け方。無ければ null
        private static System.Func<CardData, bool> FindUseless(CardData[] deck)
        {
            // 回復反転が無ければ、敵を回復するだけ
            if (deck.Any(HealsOpponent) && !deck.Any(ReversesHeal)) return HealsOpponent;
            // 1段でも欠けると、何も起きない
            if (deck.Any(IsChainStep) && !HasEveryChainStep(deck)) return IsChainStep;
            return null;
        }

        private static bool HealsOpponent(CardData card) => card.Effects.Any(effect => effect is OpponentHealCardEffect);

        private static bool ReversesHeal(CardData card)
        {
            return card.Effects.Any(effect => effect is HealReversalCardEffect || effect is HealReversalAllCardEffect);
        }

        private static bool IsChainStep(CardData card) => card.Effects.Any(effect => effect is ExploitChainCardEffect);

        private static bool HasEveryChainStep(CardData[] deck)
        {
            var chain = deck.SelectMany(card => card.Effects).OfType<ExploitChainCardEffect>().ToList();
            return Enumerable.Range(1, chain[0].FinalStep).All(step => chain.Any(effect => effect.Step == step));
        }

        private static CardData[] Fill(List<(CardData card, int index)> candidates, AutoDeckRule rule)
        {
            var picked = new List<(CardData card, int index)>();
            foreach (var core in rule.CoreCards)
            {
                Pick(candidates.Where(x => x.card == core), 1, maxCopies: 0);
            }
            foreach (CardRole role in System.Enum.GetValues(typeof(CardRole)))
            {
                int alreadyIn = picked.Count(x => RoleOf(x.card) == role);
                Pick(candidates.Where(x => RoleOf(x.card) == role), rule.CountOf(role) - alreadyIn, rule.MaxCopiesPerCard);
            }
            Pick(candidates, rule.DeckSize, rule.MaxCopiesPerCard);
            // 重ねないと枚数が揃わないなら、揃えるほうを取る
            Pick(candidates, rule.DeckSize, maxCopies: 0);
            return picked.Select(x => x.card).ToArray();

            void Pick(IEnumerable<(CardData card, int index)> from, int count, int maxCopies)
            {
                foreach (var candidate in from)
                {
                    if (count <= 0 || picked.Count >= rule.DeckSize) return;
                    if (picked.Contains(candidate)) continue;
                    if (maxCopies > 0 && picked.Count(x => x.card == candidate.card) >= maxCopies) continue;
                    picked.Add(candidate);
                    count--;
                }
            }
        }

        // 入れたい順に並べる。同じカードの複数枚は別々の候補で、デッキに入れられる上限を超えた分は外す
        private static List<(CardData card, int index)> Rank(IReadOnlyList<CardData> owned, AutoDeckOrder order)
        {
            var cards = owned.Select((card, index) => (card, index)).Where(x => x.card != null);
            var ranked = order == AutoDeckOrder.CheapFirst
                ? cards.OrderBy(x => x.card.Cost).ThenByDescending(x => (int)x.card.Rarity)
                : cards.OrderByDescending(x => (int)x.card.Rarity).ThenBy(x => x.card.Cost);

            var copies = new Dictionary<CardData, int>();
            return ranked.ThenBy(x => x.index).Where(x =>
            {
                copies.TryGetValue(x.card, out int count);
                copies[x.card] = count + 1;
                return DeckRule.CanAddCopy(x.card, count);
            }).ToList();
        }
    }
}
