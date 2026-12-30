using System;
using UnityEngine;
using UnityEngine.EventSystems;

namespace ToriStudio.MemoryRogue.Features.Cards
{
    /// <summary>
    /// カードを並べるリストの1枚分（CollectionCardView.prefab）。コマンドコレクションと戦闘の捨て札・パージの一覧が使う。
    /// 伏せるカードは「？」のカードにし、カーソルを合わせたことは伏せたカードでも伝える。
    /// スクロールで使い回されるので、合わせたときはその時点の値を渡す。
    /// </summary>
    public sealed class CardListItemView : CardView, IPointerEnterHandler
    {
        [SerializeField] private GameObject _cardRoot;
        [SerializeField] private GameObject _lockedRoot;
        [SerializeField] private GameObject _selectedMark;
        [SerializeField] private GameObject _lockedSelectedMark;

        private Action<CardData> _onHovered;

        public void Bind(CardData cardData, bool isDiscovered, bool isSelected, Action<CardData> onHovered)
        {
            _onHovered = onHovered;
            SetCardData(cardData);
            _cardRoot.SetActive(isDiscovered);
            _lockedRoot.SetActive(!isDiscovered);
            if (_selectedMark != null)
            {
                _selectedMark.SetActive(isDiscovered && isSelected);
            }
            if (_lockedSelectedMark != null)
            {
                _lockedSelectedMark.SetActive(!isDiscovered && isSelected);
            }
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            _onHovered?.Invoke(CardData);
        }
    }
}
