using System;
using System.Collections.Generic;
using UnityEngine;
using ToriStudio.MemoryRogue.Foundation.GameData;

namespace ToriStudio.MemoryRogue.Features.Cards
{
    /// <summary>
    /// おまかせの癖1つ（速攻、ウイルスなど）: 役割の枠、優先して入れるカード、残りの選び方。組むのは AutoDeckBuilder。
    /// 今はシミュレータで選ぶためだけのもので、本編のおまかせとファーストビルドは RunBalance の枠を使う。
    /// </summary>
    [CreateAssetMenu(fileName = "AutoDeckStyle", menuName = "Card/AutoDeckStyleData")]
    [DataCategory("おまかせの癖", 85)]
    public sealed class AutoDeckStyleData : GameDataAsset
    {
        /// <summary>
        /// 優先して入れるカード1種類と、その枚数。
        /// </summary>
        [Serializable]
        private sealed class CoreCard
        {
            [SerializeField] private CardData _card;
            [SerializeField][Min(1)] private int _count = 1;

            public CardData Card => _card;
            public int Count => _count;
        }

        [SerializeField] private string _label;
        [SerializeField][TextArea] private string _note;

        [Header("役割ごとの枚数（合計がデッキの枚数）")]
        [SerializeField][Min(0)] private int _attackCount = 10;
        [SerializeField][Min(0)] private int _defenseCount = 6;
        [SerializeField][Min(0)] private int _supportCount = 4;

        [Header("持っていれば、上から順に先に入れる")]
        [SerializeField] private CoreCard[] _coreCards = new CoreCard[0];

        [Header("残りの埋め方（重ねる上限は 0 で決めない）")]
        [SerializeField][Min(0)] private int _maxCopiesPerCard = 3;
        [SerializeField] private AutoDeckOrder _order;

        public override string DisplayName => string.IsNullOrEmpty(_label) ? name : _label;
        public string Note => _note;

        public AutoDeckRule CreateRule()
        {
            return CreateRule(_attackCount, _defenseCount, _supportCount);
        }

        // 枠だけを変えて試すため
        public AutoDeckRule CreateRule(int attackCount, int defenseCount, int supportCount)
        {
            var cards = new List<CardData>();
            foreach (var core in _coreCards)
            {
                if (core.Card == null) continue;
                for (int i = 0; i < core.Count; i++)
                {
                    cards.Add(core.Card);
                }
            }
            return new AutoDeckRule(attackCount, defenseCount, supportCount, cards, _maxCopiesPerCard, _order);
        }
    }
}
