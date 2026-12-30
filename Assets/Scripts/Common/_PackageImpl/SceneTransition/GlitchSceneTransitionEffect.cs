using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.UI;
using ToriStudio.Framework2D.VContainer;
using ToriStudio.SceneTransitions;
using ToriStudio.MemoryRogue.Common.PackageImpl.SoundPlayback;
using ToriStudio.MemoryRogue.Common.Views;
using ToriStudio.MemoryRogue.Common.VisualMotion;

namespace ToriStudio.MemoryRogue.Common.PackageImpl.SceneTransition
{
    /// <summary>
    /// このゲームのシーン遷移の見た目（ISceneTransitionHandle）。横に割った帯が左右から滑り込んで覆い、抜けて新しい画面を見せる。
    /// いつ覆い、いつ明けるかは SceneTransitionFacade が決める。システムのシートの一番上なので、一番手前に描く。
    /// 遷移中は画面全体で入力を受け止めて、二度押しで遷移が重ならないようにする。
    /// </summary>
    [RequireComponent(typeof(Canvas))]
    public sealed class GlitchSceneTransitionEffect : ManagedComponentBase, ISceneTransitionHandle
    {
        [SerializeField] private SceneTransitionMotion _motion = new SceneTransitionMotion();
        // 遷移中だけ有効にする
        [SerializeField] private Graphic _inputBlocker;
        [SerializeField] private CommonText _loadingText;

        // 実時間。ローディング表示を出すかどうかに使う
        private float _waited;

        private float Width => ((RectTransform)transform).rect.width;

        // 隠れた状態から始める
        protected override void OnInitialize()
        {
            SetVisible(false);
        }

        public async UniTask ShowAsync(CancellationToken token)
        {
            SePlayer.PlaySe(SeId.Transition);
            SetVisible(true);
            await SlideAsync(covering: true, token);
            _waited = 0f;
        }

        public void SetProgress(float progress)
        {
            _waited += DeltaTime();
            if (!_motion.ApplyLoading(_waited, progress)) return;

            bool cursor = (int)(Time.unscaledTime * 3f) % 2 == 0;
            _loadingText.SetText(cursor ? "// LOADING_" : "// LOADING");
        }

        public async UniTask HideAsync(CancellationToken token)
        {
            _motion.HideLoading();
            await SlideAsync(covering: false, token);
            SetVisible(false);
        }

        // 読み込み直後の長い1フレームで演出が飛ばないよう、上限を付ける
        private float DeltaTime() => MotionTimeHelper.Cap(Time.unscaledDeltaTime, 1f / 30f);

        private async UniTask SlideAsync(bool covering, CancellationToken token)
        {
            _motion.Begin(covering);
            while (!_motion.IsFinished)
            {
                _motion.Advance(DeltaTime(), Width);
                await UniTask.Yield(PlayerLoopTiming.Update, token);
            }
            _motion.Finish(Width);
        }

        private void SetVisible(bool isVisible)
        {
            GetComponent<Canvas>().enabled = isVisible;
            if (_inputBlocker != null)
            {
                _inputBlocker.raycastTarget = isVisible;
            }
            if (!isVisible)
            {
                _motion.HideLoading();
                _motion.HideGlitch();
            }
        }
    }
}
