using UnityEngine;
using ToriStudio.Framework2D.VContainer;
using ToriStudio.MemoryRogue.Foundation.VisualMotion;

namespace ToriStudio.MemoryRogue.BattleScene.Piles
{
    /// <summary>
    /// 実行リストへ命令を書き込む演出（差し込み・書き換え）を、いつ再生・停止するかだけを受け持つ。
    /// 見た目の計算は CardWriteMotion
    /// </summary>
    public sealed class QueuedCardWriteEffectView : ManagedComponentBase
    {
        [SerializeField] private CardWriteMotion _motion = new CardWriteMotion();

        protected override void OnInitialize()
        {
        }

        protected override void OnUpdate()
        {
            _motion.Tick(Time.deltaTime);
        }

        public void PlayInsert()
        {
            _motion.Play(withInsert: true);
        }

        public void PlayRewrite()
        {
            _motion.Play(withInsert: false);
        }

        public void Stop()
        {
            _motion.Stop();
        }

        // 使い回しで非アクティブにされても、途中の状態を残さない
        private void OnDisable()
        {
            _motion.Stop();
        }
    }
}
