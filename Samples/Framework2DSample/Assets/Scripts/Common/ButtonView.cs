using System;
using UnityEngine;
using UnityEngine.UI;
using ToriStudio.Framework2D.VContainer;

namespace Framework2DSample
{
    /// <summary>
    /// 押すと音が鳴るボタン。押されたことを知らせるだけで、何が起きるかは Presenter が決める。
    /// 効果音の口（SePlayer）は基底が注入で受け取っている
    /// </summary>
    public sealed class ButtonView : ManagedComponentBase
    {
        [SerializeField] private Button _button;

        public event Action Clicked;

        protected override void OnInitialize()
        {
            _button.onClick.AddListener(HandleClick);
        }

        public void SetInteractable(bool interactable)
        {
            _button.interactable = interactable;
        }

        private void HandleClick()
        {
            SePlayer.PlaySe(SeIds.Click);
            Clicked?.Invoke();
        }
    }
}
