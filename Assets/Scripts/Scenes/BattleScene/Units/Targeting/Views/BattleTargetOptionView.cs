using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using ToriStudio.Framework2D.VContainer;
using ToriStudio.MemoryRogue.Foundation.Views;
using ToriStudio.MemoryRogue.Foundation.VisualMotion;

namespace ToriStudio.MemoryRogue.BattleScene.Units
{
    /// <summary>
    /// 対象の候補一覧の1件。立ち絵のアイコンと HP、指している間の見た目を持ち、クリックとカーソルの出入りを流す。
    /// </summary>
    public sealed class BattleTargetOptionView : ManagedComponentBase, IPointerEnterHandler, IPointerExitHandler, IPointerClickHandler
    {
        [SerializeField] private Image _portrait;
        [SerializeField] private CommonText _hpText;
        [SerializeField] private TargetOptionMotion _motion = new TargetOptionMotion();

        private Action _onClicked;
        private Action<bool> _onHoverChanged;
        private bool _isHovered;

        public RectTransform RectTransform => (RectTransform)transform;

        protected override void OnInitialize()
        {
        }

        public void Bind(Sprite portrait, string hpText, Action onClicked, Action<bool> onHoverChanged)
        {
            _portrait.sprite = portrait;
            _portrait.enabled = portrait != null;
            _hpText.SetText(hpText);
            _onClicked = onClicked;
            _onHoverChanged = onHoverChanged;
            SetHovered(false, notify: false);
        }

        public void SetActive(bool isActive)
        {
            gameObject.SetActive(isActive);
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            SetHovered(true, notify: true);
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            SetHovered(false, notify: true);
        }

        public void OnPointerClick(PointerEventData eventData)
        {
            _onClicked?.Invoke();
        }

        // 閉じられたときは OnPointerExit が飛ばないので、ここで指していた状態を戻す
        private void OnDisable()
        {
            if (_isHovered)
            {
                SetHovered(false, notify: true);
            }
        }

        private void SetHovered(bool isHovered, bool notify)
        {
            _isHovered = isHovered;
            _motion.SetHovered(transform, isHovered);
            if (notify)
            {
                _onHoverChanged?.Invoke(isHovered);
            }
        }
    }
}
