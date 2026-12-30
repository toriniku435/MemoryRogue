using System;
using UnityEngine;
using ToriStudio.MemoryRogue.Foundation.Views;

namespace ToriStudio.MemoryRogue.BattleScene.Windows
{
    /// <summary>
    /// 戦闘のウインドウを作る親と、ウインドウを開くボタン。ViewHolder の中で Inspector から設定する。
    /// </summary>
    [Serializable]
    public sealed class BattleWindowViews
    {
        [SerializeField] private CommonButton _menuButton;
        [SerializeField] private CommonText _menuButtonLabel;
        [SerializeField] private CommonButton _logButton;
        [SerializeField] private CommonText _logButtonLabel;
        [SerializeField] private RectTransform _popupCanvas;

        public CommonButton MenuButton => _menuButton;
        public CommonText MenuButtonLabel => _menuButtonLabel;
        public CommonButton LogButton => _logButton;
        public CommonText LogButtonLabel => _logButtonLabel;
        public RectTransform PopupCanvas => _popupCanvas;
    }
}
