using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using ToriStudio.Framework2D.VContainer;
using ToriStudio.MemoryRogue.Common.PackageImpl.SoundPlayback;
using ToriStudio.MemoryRogue.Common.Views;
using ToriStudio.MemoryRogue.Features.Cards;
using ToriStudio.MemoryRogue.Features.Palette;

namespace ToriStudio.MemoryRogue.Window.CardShop.Views
{
    /// <summary>
    /// シングルの一覧の1行（カード1種類）。絵・名前・レアリティの色・値段・残り数を出すだけ。
    /// スクロールで使い回されるので、押されたときはクリック時点で渡された値を返す。
    /// </summary>
    public sealed class SingleCardView : ManagedComponentBase, IPointerClickHandler
    {
        [SerializeField] private CommonText _nameText;
        [SerializeField] private CommonText _priceText;
        [SerializeField] private CommonText _stockText;
        [SerializeField] private Image _illustrationImage;
        [SerializeField] private Image _background;
        [SerializeField] private GameObject _selectedMark;
        [SerializeField] private Image _rarityFrame;
        [SerializeField] private CanvasGroup _canvasGroup;
        [SerializeField] private GameObject _deckLimitBadge;
        [SerializeField] private CommonText _deckLimitText;

        [SerializeField] private Color _defaultColor = new Color(0f, 0.59f, 0.78f, 0.6f);
        [SerializeField] private Color _selectedColor = new Color(0f, 0.94f, 1f, 1f);
        [SerializeField] private Color _priceColor = new Color(0.91f, 0.98f, 1f, 1f);
        [SerializeField] private GamePalette _palette;

        private CardData _card;
        private Action<CardData> _onClicked;

        protected override void OnInitialize()
        {
        }

        public void Bind(
            CardData card,
            string displayName,
            bool isSelected,
            string price,
            bool isAffordable,
            string stock,
            bool isSoldOut,
            Action<CardData> onClicked)
        {
            _card = card;
            _onClicked = onClicked;
            _nameText.SetText(displayName);
            _priceText.SetText(price);
            _priceText.color = isAffordable && !isSoldOut ? _priceColor : _palette.Unmet;
            _stockText.SetText(stock);
            _background.color = isSelected ? _selectedColor : _defaultColor;
            if (_selectedMark != null)
            {
                _selectedMark.SetActive(isSelected);
            }
            if (_rarityFrame != null)
            {
                _rarityFrame.color = _palette.GetColor(card.Rarity);
            }
            // 売り切れても中身は見られるよう、押せなくはしない（暗くするだけ）
            if (_canvasGroup != null)
            {
                _canvasGroup.alpha = isSoldOut ? 0.45f : 1f;
            }

            _illustrationImage.sprite = card.Illustration;
            _illustrationImage.enabled = card.Illustration != null;

            if (_deckLimitBadge == null) return;
            bool limited = card.MaxCopiesInDeck > 0;
            _deckLimitBadge.SetActive(limited);
            if (limited)
            {
                _deckLimitText.SetText(card.MaxCopiesInDeck.ToString());
            }
        }

        public void OnPointerClick(PointerEventData eventData)
        {
            SePlayer.PlaySe(SeId.CardSelect);
            _onClicked?.Invoke(_card);
        }
    }
}
