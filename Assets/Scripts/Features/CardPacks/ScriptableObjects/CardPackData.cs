using UnityEngine;
using ToriStudio.MemoryRogue.Features.Cards;
using ToriStudio.MemoryRogue.Foundation.GameData;

namespace ToriStudio.MemoryRogue.Features.CardPacks
{
    /// <summary>
    /// パック1種類分（値段、出る数、中身、レアリティごとの当たりやすさ、絵）。
    /// 表示名と説明は _id をキーに CardPackName / CardPackDescription テーブルから引く。
    /// </summary>
    [CreateAssetMenu(fileName = "NewCardPackData", menuName = "Cards/CardPackData")]
    [DataCategory("チップ", 30)]
    public class CardPackData : GameDataAsset
    {
        [SerializeField] private string _id;

        [SerializeField][Min(0)] private int _price;

        [SerializeField][Min(1)] private int _cardCount = 3;

        // ここに無いレアリティは重みを付けても出ない
        [SerializeField] private CardData[] _cards;

        [SerializeField] private RarityWeight[] _rarityWeights;

        [SerializeField] private Sprite _illustration;

        public string Id => _id;
        public int Price => _price;
        public int CardCount => _cardCount;
        public Sprite Illustration => _illustration;

        // 空欄の要素も含めてそのまま
        public System.Collections.Generic.IReadOnlyList<CardData> Cards => _cards ?? new CardData[0];

        // 重複と空欄は除く
        public System.Collections.Generic.IReadOnlyList<CardData> DistinctCards
        {
            get
            {
                var cards = new System.Collections.Generic.List<CardData>();
                foreach (var card in Cards)
                {
                    if (card != null && !cards.Contains(card))
                    {
                        cards.Add(card);
                    }
                }
                return cards;
            }
        }

        public System.Collections.Generic.IReadOnlyList<RarityWeight> RarityWeights => _rarityWeights ?? new RarityWeight[0];

        // 中身が空でも重みが全部0でも、例外にせず空配列を返す
        public CardData[] Open(int packCount, System.Random random)
        {
            if (packCount <= 0) return new CardData[0];

            return OpenCards(packCount * _cardCount, random);
        }

        // ちょうど cardCount 個を引く（パック何個分かに割り切れなくてよい）。ファーストビルドの確定枠の残りを引くのに使う
        public CardData[] OpenCards(int cardCount, System.Random random)
        {
            if (cardCount <= 0) return new CardData[0];

            return CardPackOpener.Open(_cards, _rarityWeights, cardCount, random);
        }
    }
}
