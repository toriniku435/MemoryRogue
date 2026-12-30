using UnityEngine;
using ToriStudio.Framework2D.VContainer;
using ToriStudio.MemoryRogue.Foundation.VisualMotion;

namespace ToriStudio.MemoryRogue.BattleScene.Units
{
    /// <summary>
    /// 敵の頭上に出す優先ターゲットの印（下向きの黄色いカーソルと TARGET の文字）の表示と動き。
    /// 出すかどうかは PriorityTargetPresenter が決める。
    /// </summary>
    public sealed class BattlePriorityTargetView : ManagedComponentBase
    {
        private const float MaxDeltaTime = 1f / 30f;

        // 自分自身は表示の切り替えだけに使い、開く・揺れるのはこの子
        [SerializeField] private CanvasGroup _canvasGroup;
        [SerializeField] private LineOpenMotion _openMotion = new LineOpenMotion(0.16f, 0.05f, flickerAlpha: 0.35f);
        [SerializeField] private SwingMotion _bob = new SwingMotion(
            Vector2.up,
            new SwingSettings(3f, 3f, Mathf.PI * 2f / 0.9f, 2f));

        protected override void OnInitialize()
        {
            _openMotion.Bind(_bob.Target, _canvasGroup);
        }

        protected override void OnUpdate()
        {
            _openMotion.Tick(MotionTimeHelper.Cap(Time.unscaledDeltaTime, MaxDeltaTime));
            _bob.Apply(Time.unscaledTime);
        }

        public void SetVisible(bool isVisible)
        {
            if (isVisible == gameObject.activeSelf) return;

            gameObject.SetActive(isVisible);
            if (!isVisible) return;
            _openMotion.Open();
            _bob.Restart(Time.unscaledTime);
            _bob.Apply(Time.unscaledTime);
        }
    }
}
