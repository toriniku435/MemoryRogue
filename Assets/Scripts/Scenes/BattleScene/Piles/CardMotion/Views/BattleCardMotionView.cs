using System;
using UnityEngine;
using ToriStudio.Framework2D.VContainer;
using ToriStudio.MemoryRogue.Foundation.VisualMotion;

namespace ToriStudio.MemoryRogue.BattleScene.Piles
{
    /// <summary>
    /// カードがどこへ去るか。去り方（見た目）と行き先の意味を兼ねる
    /// </summary>
    public enum CardExitStyle
    {
        Discard,
        Upload,
        Execute,
        Return,
    }

    /// <summary>
    /// カード1枚の動き（CardFlightMotion）を進める。目標の位置を決めるのは Presenter。
    /// 動きそのものは持たず、飛んでいる間は押せなくすることと、退場し終えたと知らせることだけを受け持つ。
    /// </summary>
    public sealed class BattleCardMotionView : ManagedComponentBase
    {
        [SerializeField] private CardFlightMotion _motion = new CardFlightMotion();

        private Action _onExitComplete;

        public bool IsExiting => _motion.IsExiting;

        protected override void OnInitialize()
        {
        }

        protected override void OnUpdate()
        {
            switch (_motion.Tick(Time.deltaTime, Time.time))
            {
                case CardFlightEvent.Entered:
                    SetRaycast(true);
                    break;
                case CardFlightEvent.Exited:
                    // 知らせた先ですぐ使い回されるので、先に手放す
                    var callback = _onExitComplete;
                    _onExitComplete = null;
                    callback?.Invoke();
                    break;
            }
        }

        public void ResetForReuse()
        {
            _motion.ResetForReuse();
            SetRaycast(true);
        }

        public void SnapTo(Vector2 position) => _motion.SnapTo(position);

        public void MoveTo(Vector2 position) => _motion.MoveTo(position);

        public void PlayEnter(Vector2 from, Vector2 to, float delay)
        {
            SetRaycast(false);
            _motion.PlayEnter(from, to, delay);
        }

        public void PlayExit(Vector2 to, CardExitStyle style, float delay, Action onComplete)
        {
            _onExitComplete = onComplete;
            SetRaycast(false);
            _motion.PlayExit(to, withFlash: style == CardExitStyle.Execute, delay);
        }

        public void SetSelected(bool isSelected) => _motion.SetSelected(isSelected);

        private void SetRaycast(bool blocks)
        {
            if (_motion.Group != null)
            {
                _motion.Group.blocksRaycasts = blocks;
            }
        }
    }
}
