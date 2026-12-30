using R3;
using UnityEngine;
using ToriStudio.Framework2D.VContainer;
using ToriStudio.MemoryRogue.Foundation.Views;

namespace ToriStudio.MemoryRogue.Window.Options.Views
{
    /// <summary>
    /// 「◀ 値 ▶」で選ぶ項目（言語・画面モードなど）。矢印が押されたことを伝え、渡された値の名前を見せるだけ。
    /// どの値が並ぶか・回すと何になるかは Presenter（とそのモデル）が決める。
    /// </summary>
    public sealed class OptionSelectorView : ManagedComponentBase
    {
        [SerializeField] private CommonText _labelText;
        [SerializeField] private CommonText _valueText;
        [SerializeField] private CommonButton _previousButton;
        [SerializeField] private CommonButton _nextButton;

        // 前なら -1、次なら +1
        private readonly Subject<int> _stepped = new Subject<int>();
        public Observable<int> Stepped => _stepped;

        protected override void OnInitialize()
        {
            _previousButton.RegisterClick(HandlePrevious);
            _nextButton.RegisterClick(HandleNext);
        }

        public void SetLabel(string label)
        {
            _labelText.SetText(label);
        }

        public void SetValue(string value)
        {
            _valueText.SetText(value);
        }

        public void SetInteractable(bool interactable)
        {
            _previousButton.interactable = interactable;
            _nextButton.interactable = interactable;
        }

        private void HandlePrevious() => _stepped.OnNext(-1);
        private void HandleNext() => _stepped.OnNext(1);
    }
}
