using System;
using System.Collections.Generic;
using UnityEngine;
using ToriStudio.Framework2D.VContainer;

namespace ToriStudio.MemoryRogue.TitleScene.Views
{
    [Serializable]
    /// <summary>
    /// タイトルのシーンに置いた View（モードのボタン、ロゴ、ウインドウを生成する親）。
    /// </summary>
    public sealed class TitleSceneViewHolder : ViewHolderBase
    {
        [Header("Logo")]
        [SerializeField] private TitleLogoGlitchView _logoGlitch;

        [Header("Buttons")]
        [SerializeField] private TitleModeButtonView[] _modeButtons;

        [Header("Windows")]
        // ウインドウはシーンに置かず、ここに生成する
        [SerializeField] private RectTransform _popupCanvas;

        public IReadOnlyList<TitleModeButtonView> ModeButtons => _modeButtons;
        public RectTransform PopupCanvas => _popupCanvas;
        public TitleLogoGlitchView LogoGlitch => _logoGlitch;
    }
}
