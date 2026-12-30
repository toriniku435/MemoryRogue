using System.Collections.Generic;
using UnityEngine;
using ToriStudio.MemoryRogue.Features.CardPacks;
using ToriStudio.MemoryRogue.Features.Cards;
using ToriStudio.MemoryRogue.Foundation.GameData;

namespace ToriStudio.MemoryRogue.TitleScene.ScriptableObjects
{
    /// <summary>
    /// コマンドコレクションに、マーケットのパック（RunBalance.ShopPacks）のほかに並べるカード（_otherCards。パックからは出ないもの）を持つ。
    /// 敵専用のカードは入れない。
    /// </summary>
    [CreateAssetMenu(fileName = "CardCollection", menuName = "Collection/CardCollectionData")]
    [DataCategory("コレクション", 100)]
    public sealed class CardCollectionData : GameDataAsset
    {
        [SerializeField] private CardData[] _otherCards = new CardData[0];

        // 「すべて」のタブの並び
        public IReadOnlyList<CardData> CreateAllCards(IReadOnlyList<CardPackData> packs)
        {
            return CardPackHelper.CreateCardList(packs, _otherCards);
        }
    }
}
