using UnityEngine;
using ToriStudio.Framework2D.VContainer;
using ToriStudio.MemoryRogue.Features.Cards;
using ToriStudio.MemoryRogue.Foundation.Views;

namespace ToriStudio.MemoryRogue.Window.DeckEdit.Views
{
    /// <summary>
    /// 選んだカードを拡大表示するサブビュー。増やすボタンはいつも、減らすボタンはデッキ側から開いたときだけ出す。
    /// </summary>
    public sealed class DeckEditSubView : ManagedComponentBase
    {
        [SerializeField] private GameObject _root;
        [SerializeField] private CardView _cardView;
        [SerializeField] private CommonButton _addButton;
        [SerializeField] private CommonButton _removeButton;
        [SerializeField] private CommonText _statusText;
        // _root の外に置く
        [SerializeField] private GameObject _emptyHint;

        public CommonButton AddButton => _addButton;
        public CommonButton RemoveButton => _removeButton;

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

        public void Show(CardData cardData, string status, bool canAdd, bool showRemove, bool canRemove)
        {
            _root.SetActive(true);
            if (_emptyHint != null)
            {
                _emptyHint.SetActive(false);
            }
            _cardView.SetCardData(cardData);
            _statusText.SetText(status);

            _addButton.interactable = canAdd;
            _removeButton.gameObject.SetActive(showRemove);
            _removeButton.interactable = canRemove;
        }
    }
}
