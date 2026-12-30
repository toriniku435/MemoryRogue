using UnityEngine;
using ToriStudio.Framework2D.VContainer;

namespace ToriStudio.MemoryRogue.Features.Cards
{
    /// <summary>
    /// カードの一覧（コマンドコレクション、戦闘の捨て札・パージ）で、カーソルを合わせたカードを大きく見せる。
    /// 伏せているカードは伏せたカード（「？」）のまま見せ、まだ何も合わせていないときは案内を出す。
    /// </summary>
    public sealed class CardListDetailView : ManagedComponentBase
    {
        [SerializeField] private GameObject _root;
        [SerializeField] private CardView _cardView;
        // _root の中で _cardView と同じ場所に置く
        [SerializeField] private GameObject _lockedCard;
        // _root の外に置く
        [SerializeField] private GameObject _emptyHint;

        protected override void OnInitialize()
        {
        }

        public void Hide()
        {
            _root.SetActive(false);
            if (_emptyHint != null)
            {
                _emptyHint.SetActive(true);
            }
        }

        public void Show(CardData cardData, bool isDiscovered)
        {
            _root.SetActive(true);
            if (_emptyHint != null)
            {
                _emptyHint.SetActive(false);
            }
            _cardView.gameObject.SetActive(isDiscovered);
            if (_lockedCard != null)
            {
                _lockedCard.SetActive(!isDiscovered);
            }
            // 名前や説明が見えないよう、伏せているときは中身を描かない
            if (isDiscovered)
            {
                _cardView.SetCardData(cardData);
            }
        }
    }
}
