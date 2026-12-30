using System;
using UnityEngine;
using ToriStudio.MemoryRogue.Foundation.Views;

namespace ToriStudio.MemoryRogue.MapScene.Windows
{
    /// <summary>
    /// マップのウインドウを作る親と、ウインドウを開くボタン。ViewHolder の中で Inspector から設定する。
    /// </summary>
    [Serializable]
    public sealed class MapWindowViews
    {
        [SerializeField] private CommonButton _deckEditButton;
        [SerializeField] private CommonText _deckEditLabel;
        [SerializeField] private CommonButton _cardShopButton;
        [SerializeField] private CommonText _cardShopLabel;
        [SerializeField] private CommonButton _unitUpgradeButton;
        [SerializeField] private CommonText _unitUpgradeLabel;
        [SerializeField] private CommonButton _enemyDetailButton;
        [SerializeField] private CommonText _enemyDetailLabel;
        [SerializeField] private CommonButton _menuButton;
        [SerializeField] private CommonText _menuLabel;
        [SerializeField] private RectTransform _popupCanvas;

        public CommonButton DeckEditButton => _deckEditButton;
        public CommonText DeckEditLabel => _deckEditLabel;
        public CommonButton CardShopButton => _cardShopButton;
        public CommonText CardShopLabel => _cardShopLabel;
        public CommonButton UnitUpgradeButton => _unitUpgradeButton;
        public CommonText UnitUpgradeLabel => _unitUpgradeLabel;
        public CommonButton EnemyDetailButton => _enemyDetailButton;
        public CommonText EnemyDetailLabel => _enemyDetailLabel;
        public CommonButton MenuButton => _menuButton;
        public CommonText MenuLabel => _menuLabel;
        public RectTransform PopupCanvas => _popupCanvas;
    }
}
