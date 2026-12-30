using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using ToriStudio.Framework2D.VContainer;
using ToriStudio.MemoryRogue.Common.PackageImpl.SoundPlayback;
using ToriStudio.MemoryRogue.Common.Views;
using ToriStudio.MemoryRogue.Features.CardPacks;
using ToriStudio.MemoryRogue.Features.Palette;

namespace ToriStudio.MemoryRogue.Window.CardShop.Views
{
    /// <summary>
    /// 一覧に並ぶパック1つ分の行。スクロールで使い回されるので、押されたときはクリック時点で渡された値を返す。
    /// </summary>
    public sealed class CardPackView : ManagedComponentBase, IPointerClickHandler
    {
        [SerializeField] private CommonText _nameText;
        [SerializeField] private CommonText _priceText;
        [SerializeField] private Image _background;
        [SerializeField] private Color _defaultColor = new Color(0f, 0.59f, 0.78f, 0.6f);
        [SerializeField] private Color _selectedColor = new Color(0f, 0.94f, 1f, 1f);
        [SerializeField] private GameObject _selectedMark;
        [SerializeField] private Image _illustrationImage;
        // 押す前から買えないと分かるよう、1つも買えないときは値段の色を変える
        [SerializeField] private Color _priceColor = new Color(0.91f, 0.98f, 1f, 1f);
        [SerializeField] private GamePalette _palette;

        private CardPackData _pack;
        private Action<CardPackData> _onClicked;

        protected override void OnInitialize()
        {
        }

        public void Bind(
            CardPackData pack,
            string displayName,
            bool isSelected,
            int price,
            bool isAffordable,
            Action<CardPackData> onClicked)
        {
            _pack = pack;
            _onClicked = onClicked;
            _nameText.SetText(displayName);
            _priceText.SetText($"{price} TKN / {pack.CardCount}個");
            _priceText.color = isAffordable ? _priceColor : _palette.Unmet;
            _background.color = isSelected ? _selectedColor : _defaultColor;
            if (_selectedMark != null)
            {
                _selectedMark.SetActive(isSelected);
            }

            if (_illustrationImage != null)
            {
                _illustrationImage.sprite = pack.Illustration;
                _illustrationImage.enabled = pack.Illustration != null;
            }
        }

        public void OnPointerClick(PointerEventData eventData)
        {
            SePlayer.PlaySe(SeId.CardSelect);
            _onClicked?.Invoke(_pack);
        }
    }
}
