using UnityEngine;
using UnityEngine.UI;
using ToriStudio.Framework2D.VContainer;
using ToriStudio.MemoryRogue.Foundation.Views;

namespace ToriStudio.MemoryRogue.Window.CardShop.Views
{
    /// <summary>
    /// 選んだパックかカード（シングル）の購入パネル。個数の増減と購入ボタンを持ち、渡された文と絵を出すだけ。
    /// パックなら役割の1行と説明、シングルならレアリティ・コスト・残り数の1行と効果の説明を、同じ欄に出す。
    /// </summary>
    public sealed class CardShopPurchaseView : ManagedComponentBase
    {
        [SerializeField] private GameObject _root;
        [SerializeField] private CommonText _packNameText;
        [SerializeField] private CommonText _installInfoText;
        [SerializeField] private CommonText _descriptionText;
        [SerializeField] private CommonText _quantityText;
        [SerializeField] private CommonText _totalPriceText;
        [SerializeField] private CommonButton _increaseButton;
        [SerializeField] private CommonButton _decreaseButton;
        [SerializeField] private CommonButton _buyButton;
        [SerializeField] private CommonText _buyLabel;
        // どちらも _root の外に置く
        [SerializeField] private Image _illustrationImage;
        [SerializeField] private GameObject _emptyHint;
        [SerializeField] private GameObject _deckLimitBadge;
        [SerializeField] private CommonText _deckLimitText;
        [SerializeField] private GameObject _deckLimitLabel;
        [SerializeField] private CommonText _deckLimitLabelText;

        public CommonButton IncreaseButton => _increaseButton;
        public CommonButton DecreaseButton => _decreaseButton;
        public CommonButton BuyButton => _buyButton;
        public CommonText BuyLabel => _buyLabel;

        protected override void OnInitialize()
        {
        }

        public void SetEmptyHint(string text)
        {
            if (_emptyHint == null) return;
            var hint = _emptyHint.GetComponentInChildren<CommonText>(true);
            if (hint != null)
            {
                hint.SetText(text);
            }
        }

        public void Hide()
        {
            _root.SetActive(false);
            if (_emptyHint != null)
            {
                _emptyHint.SetActive(true);
            }
        }

        public void Show(
            string packName,
            string installInfo,
            string description,
            Sprite illustration,
            int quantity,
            int totalPrice,
            bool canIncrease,
            bool canDecrease,
            bool canBuy,
            int deckLimit = 0,
            string deckLimitLabel = null)
        {
            if (_deckLimitBadge != null)
            {
                _deckLimitBadge.SetActive(deckLimit > 0);
                if (deckLimit > 0)
                {
                    _deckLimitText.SetText(deckLimit.ToString());
                }
            }
            if (_deckLimitLabel != null)
            {
                _deckLimitLabel.SetActive(!string.IsNullOrEmpty(deckLimitLabel));
                if (!string.IsNullOrEmpty(deckLimitLabel))
                {
                    _deckLimitLabelText.SetText(deckLimitLabel);
                }
            }
            _root.SetActive(true);
            if (_emptyHint != null)
            {
                _emptyHint.SetActive(false);
            }
            _packNameText.SetText(packName);
            _installInfoText.SetText(installInfo);
            _descriptionText.SetText(description);
            if (_illustrationImage != null)
            {
                _illustrationImage.sprite = illustration;
                _illustrationImage.enabled = illustration != null;
            }
            _quantityText.SetText(quantity.ToString());
            _totalPriceText.SetText($"{totalPrice} TKN");

            _increaseButton.interactable = canIncrease;
            _decreaseButton.interactable = canDecrease;
            _buyButton.interactable = canBuy;
        }
    }
}
