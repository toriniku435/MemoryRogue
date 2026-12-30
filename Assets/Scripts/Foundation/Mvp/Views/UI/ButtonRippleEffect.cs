using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using ToriStudio.Framework2D.VContainer;
using ToriStudio.MemoryRogue.Foundation.VisualMotion;

namespace ToriStudio.MemoryRogue.Foundation.Views
{
    /// <summary>
    /// ボタンに付ける波紋の演出。どの CommonButton にも後付けでき、押したときの処理には関わらない。
    /// 動きは ButtonRippleMotion が持ち、ここはポインターの出入りと押下を渡すだけ。
    /// </summary>
    public sealed class ButtonRippleEffect : ManagedComponentBase, IPointerEnterHandler, IPointerExitHandler, IPointerDownHandler
    {
        [SerializeField] private Selectable _selectable;
        [SerializeField] private ButtonRippleMotion _motion = new ButtonRippleMotion();

        private bool IsInteractable => _selectable == null || _selectable.IsInteractable();

        protected override void OnInitialize()
        {
            _motion.Prepare();
        }

        protected override void OnUpdate()
        {
            _motion.Tick(MotionTimeHelper.Cap(Time.unscaledDeltaTime), IsInteractable);
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            _motion.SetHovered(true);
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            _motion.SetHovered(false);
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            if (!IsInitialized || !IsInteractable) return;
            _motion.Press(eventData.position, eventData.pressEventCamera);
        }

        private void OnDisable()
        {
            _motion.Hide();
        }
    }
}
