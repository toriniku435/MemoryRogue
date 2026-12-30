using System;
using UnityEngine;
using UnityEngine.UI;
using ToriStudio.Framework2D.VContainer;

namespace Framework2DSample
{
    /// <summary>
    /// タイトルの View の参照。スコープの Inspector で割り当てる
    /// </summary>
    [Serializable]
    public sealed class TitleViewHolder : ViewHolderBase
    {
        [SerializeField] private Text _bestText;
        [SerializeField] private Text _lastText;
        [SerializeField] private ButtonView _startButton;

        public Text BestText => _bestText;
        public Text LastText => _lastText;
        public ButtonView StartButton => _startButton;
    }
}
