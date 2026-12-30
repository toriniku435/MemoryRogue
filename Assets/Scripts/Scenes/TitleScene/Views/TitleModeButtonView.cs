using UnityEngine;
using ToriStudio.Framework2D.VContainer;
using ToriStudio.MemoryRogue.Foundation.Views;

namespace ToriStudio.MemoryRogue.TitleScene.Views
{
    /// <summary>
    /// モード選択ボタン1つ。自分のモードとボタンを持ち、ラベルを受け取るだけで、押されたら何をするかは知らない。
    /// </summary>
    public sealed class TitleModeButtonView : ManagedComponentBase
    {
        [SerializeField] private GameMode _mode;
        [SerializeField] private CommonButton _button;
        [SerializeField] private CommonText _label;

        public GameMode Mode => _mode;
        public CommonButton Button => _button;

        protected override void OnInitialize()
        {
        }

        public void SetLabel(string label)
        {
            _label.SetText(label);
        }
    }
}
