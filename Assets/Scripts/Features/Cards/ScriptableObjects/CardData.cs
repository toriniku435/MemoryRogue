using System;
using System.Collections.Generic;
using UnityEngine;
using ToriStudio.MemoryRogue.Foundation.GameData;
using ToriStudio.MemoryRogue.Foundation.MasterData;
using ToriStudio.MemoryRogue.Foundation.Specs;

namespace ToriStudio.MemoryRogue.Features.Cards
{
    [CreateAssetMenu(fileName = "NewCardData", menuName = "Cards/CardData")]
    [DataCategory("コマンド", 10)]
    /// <summary>
    /// カード1種類のデータ（コスト、レアリティ、効果の Spec、絵、デッキの上限）。名前と説明は _id をキーにテーブルから引く。
    /// 効果から決まること（どちら側を選ぶか、説明文の数値など）もここで答える。
    /// </summary>
    public class CardData : GameDataAsset, IMasterData
    {
        [SerializeField] private string _id;
        [SerializeField][Min(0)] private int _cost;

        // パックから出る当たりやすさに使う（重みはパック側）
        [SerializeField] private CardRarity _rarity;
        [SerializeField][SpecOf(typeof(CardEffectBase))] private Spec[] _effectSpecs;

        // 効果は状態を持たないので、初めて使うときに作ってカード1種類につき1組を使い回す
        [NonSerialized] private CardEffectBase[] _effects;

        // 未設定なら窓は空のまま
        [SerializeField] private Sprite _illustration;

        // この戦闘の間は山札に戻ってこない
        [SerializeField] private bool _purgeOnUse;

        // 0 なら上限なし
        [SerializeField][Min(0)] private int _maxCopiesInDeck;

        public string Id => _id;
        public int Cost => _cost;
        public CardRarity Rarity => _rarity;
        public CardEffectBase[] Effects => _effects ??= CreateEffects();
        public bool PurgeOnUse => _purgeOnUse;
        public int MaxCopiesInDeck => _maxCopiesInDeck;

        public Sprite Illustration => _illustration;

        // そういう効果が無ければ 0
        public int HandPurgeCount
        {
            get
            {
                int count = 0;
                foreach (var effect in Effects)
                {
                    if (effect is IHandPurgeCardEffect handPurge && handPurge.HandPurgeCount > count)
                    {
                        count = handPurge.HandPurgeCount;
                    }
                }

                return count;
            }
        }

        // そういう効果が無ければ 0
        public int TokenCost
        {
            get
            {
                int cost = 0;
                foreach (var effect in Effects)
                {
                    if (effect is ITokenCostCardEffect token)
                    {
                        cost += token.TokenCost;
                    }
                }
                return cost;
            }
        }

        public bool RepeatsPrevious
        {
            get
            {
                foreach (var effect in Effects)
                {
                    if (effect is RedoCardEffect) return true;
                }
                return false;
            }
        }

        public bool ChoosesAlly
        {
            get
            {
                foreach (var effect in Effects)
                {
                    if (effect != null && effect.ChoosesAlly) return true;
                }

                return false;
            }
        }

        // Inspector で空欄のまま残された要素があり得るので、null は無視する
        public bool TargetsOpponent
        {
            get
            {
                foreach (var effect in Effects)
                {
                    if (effect != null && effect.TargetsOpponent) return true;
                }

                return false;
            }
        }

        // 数値を調整すれば説明文も追従するので、説明文に数字を直接書かない（CardDescriptionTemplateTests が見張る）
        public Dictionary<string, object> CreateDescriptionValues()
        {
            var values = new Dictionary<string, object>();
            foreach (var effect in Effects)
            {
                effect?.AddDescriptionValues(values);
            }
            return values;
        }

        private CardEffectBase[] CreateEffects()
        {
            if (_effectSpecs == null) return Array.Empty<CardEffectBase>();

            var effects = new List<CardEffectBase>(_effectSpecs.Length);
            foreach (var spec in _effectSpecs)
            {
                var effect = SpecRegistry.Create<CardEffectBase>(spec);
                if (effect != null)
                {
                    effects.Add(effect);
                }
            }
            return effects.ToArray();
        }

        private void OnValidate()
        {
            _effects = null;
        }
    }
}
