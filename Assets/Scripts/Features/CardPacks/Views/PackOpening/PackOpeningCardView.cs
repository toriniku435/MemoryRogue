using System;
using UnityEngine;
using UnityEngine.EventSystems;
using ToriStudio.MemoryRogue.Features.Cards;
using ToriStudio.MemoryRogue.Foundation.VisualMotion;

namespace ToriStudio.MemoryRogue.Features.CardPacks
{
    /// <summary>
    /// パックを開けた結果に並ぶカード1枚分。動き（ResultCardMotion）を進め、表になったことと、カーソルの出入りを伝えるだけ。
    /// 中身が見える前に詳細が出ないよう、表になるまではカーソルに反応しない。
    /// </summary>
    public sealed class PackOpeningCardView : CardView, IPointerEnterHandler, IPointerExitHandler
    {
        [SerializeField] private ResultCardMotion _motion = new ResultCardMotion();
        // 読めない大きさまで縮めて並べるときは隠す（詳細は右側に大きく出る）
        [SerializeField] private GameObject _descriptionObject;

        private Action _onEntered;
        private Action _onExited;
        private Action _onFlipped;

        protected override void OnUpdate()
        {
            if (_motion.Tick(MotionTimeHelper.Cap(Time.unscaledDeltaTime)))
            {
                var callback = _onFlipped;
                _onFlipped = null;
                callback?.Invoke();
            }
            SyncInteractable();
        }

        public void Bind(CardData cardData, Action onEntered, Action onExited)
        {
            _onEntered = onEntered;
            _onExited = onExited;
            SetCardData(cardData);
        }

        public void SetDescriptionVisible(bool isVisible)
        {
            if (_descriptionObject != null)
            {
                _descriptionObject.SetActive(isVisible);
            }
        }

        public void PlayAppear(float delay, bool faceDown = false)
        {
            _motion.PlayAppear(delay, faceDown);
            SyncInteractable();
        }

        public void PlayReveal(float delay, float charge, Color glow, bool keepGlow, Action onFlipped)
        {
            _onFlipped = onFlipped;
            _motion.PlayReveal(delay, charge, glow, keepGlow);
            SyncInteractable();
        }

        public void RevealImmediately(Color glow, bool keepGlow)
        {
            _onFlipped = null;
            _motion.RevealImmediately(glow, keepGlow);
            SyncInteractable();
        }

        public void PlayDisappear(float delay)
        {
            _motion.PlayDisappear(delay);
            SyncInteractable();
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            _onEntered?.Invoke();
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            _onExited?.Invoke();
        }

        private void OnDisable()
        {
            // 閉じたカードが「乗ったまま」を残さないように
            _onExited?.Invoke();
        }

        private void SyncInteractable()
        {
            if (_motion.Group != null)
            {
                _motion.Group.blocksRaycasts = _motion.IsSettled;
            }
        }
    }
}
