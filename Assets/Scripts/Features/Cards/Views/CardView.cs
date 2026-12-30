using UnityEngine;
using UnityEngine.UI;
using ToriStudio.Framework2D.VContainer;
using ToriStudio.MemoryRogue.Foundation.Localization;
using ToriStudio.MemoryRogue.Foundation.Views;

namespace ToriStudio.MemoryRogue.Features.Cards
{
    /// <summary>
    /// カードの情報を表示するだけの汎用 View。シーン固有の振る舞いはサブクラスで足す。
    /// </summary>
    public class CardView : ManagedComponentBase
    {
        [SerializeField] private CommonText _nameText;
        [SerializeField] private CommonText _costText;
        [SerializeField] private CommonText _descriptionText;

        // どれも未設定でよい（文字だけのカードになる）
        [SerializeField] private Image _frameImage;
        [SerializeField] private CardFrameSet _frameSet;
        [SerializeField] private Image _illustrationImage;

        // デッキを組むときの情報なので、バトルの手札・コマンドメモリー・詳細パネルでは未設定のまま
        [SerializeField] private GameObject _deckLimitBadge;
        [SerializeField] private CommonText _deckLimitText;
        // 大きく見せるカード（デッキ編集のサブビュー、購入結果の詳細、報酬）だけに付ける
        [SerializeField] private GameObject _deckLimitLabel;
        [SerializeField] private CommonText _deckLimitLabelText;

        private CardData _cardData;

        public CardData CardData => _cardData;
        public RectTransform RectTransform => (RectTransform)transform;

        // サブクラスがコストの見せ方（色など）を変えるためのもの
        protected CommonText CostText => _costText;

        protected override void OnInitialize()
        {
        }

        public void SetCardData(CardData cardData)
        {
            _cardData = cardData;
            _nameText.SetText(CardTextHelper.GetName(cardData));
            _costText.SetText(cardData.Cost.ToString());
            _descriptionText.SetText(CardTextHelper.GetDescription(cardData));

            if (_frameImage != null && _frameSet != null)
            {
                _frameImage.sprite = _frameSet.GetFrame(cardData.Rarity);
            }

            bool limited = cardData.MaxCopiesInDeck > 0;
            if (_deckLimitBadge != null)
            {
                _deckLimitBadge.SetActive(limited);
                if (limited && _deckLimitText != null)
                {
                    _deckLimitText.SetText(cardData.MaxCopiesInDeck.ToString());
                }
            }
            if (_deckLimitLabel != null)
            {
                _deckLimitLabel.SetActive(limited);
                if (limited && _deckLimitLabelText != null)
                {
                    _deckLimitLabelText.SetText(string.Format(
                        LocalizationHelper.GetUiText(UiTextKey.DeckLimit),
                        cardData.MaxCopiesInDeck));
                }
            }

            if (_illustrationImage == null) return;
            // 白い四角が出るよりよいので、絵の無いカードは窓を空けておく
            _illustrationImage.sprite = cardData.Illustration;
            _illustrationImage.enabled = cardData.Illustration != null;
        }

        public void SetActive(bool isActive)
        {
            gameObject.SetActive(isActive);
        }
    }
}
