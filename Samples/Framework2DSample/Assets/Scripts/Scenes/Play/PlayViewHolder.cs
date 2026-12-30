using System;
using UnityEngine;
using ToriStudio.Framework2D.VContainer;

namespace Framework2DSample
{
    /// <summary>
    /// 遊ぶ画面の View の参照。ウインドウは置かずに生成するので、その親だけを持つ
    /// </summary>
    [Serializable]
    public sealed class PlayViewHolder : ViewHolderBase
    {
        [SerializeField] private PlayView _playView;
        [SerializeField] private ButtonView _tapButton;
        [SerializeField] private Transform _popupParent;

        public PlayView PlayView => _playView;
        public ButtonView TapButton => _tapButton;
        public Transform PopupParent => _popupParent;
    }
}
