using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;
using ToriStudio.Framework2D.VContainer;
using ToriStudio.SceneTransitions;

namespace Framework2DSample
{
    /// <summary>
    /// 遷移の見た目（黒いフェード）。いつ覆っていつ外すかは遷移のパッケージが決める。覆っている間の入力もここで止める
    /// </summary>
    public sealed class FadeTransition : ManagedComponentBase, ISceneTransitionHandle
    {
        [SerializeField] private CanvasGroup _cover;
        [SerializeField][Min(0.01f)] private float _duration = 0.25f;

        // 起動の直後から覆っておき、最初の画面が整うまで何も見せない
        protected override void OnInitialize()
        {
            _cover.alpha = 1f;
            _cover.blocksRaycasts = true;
        }

        public UniTask ShowAsync(CancellationToken token)
        {
            _cover.blocksRaycasts = true;
            return FadeToAsync(1f, token);
        }

        public void SetProgress(float progress)
        {
        }

        public async UniTask HideAsync(CancellationToken token)
        {
            await FadeToAsync(0f, token);
            _cover.blocksRaycasts = false;
        }

        private async UniTask FadeToAsync(float alpha, CancellationToken token)
        {
            while (!Mathf.Approximately(_cover.alpha, alpha))
            {
                _cover.alpha = Mathf.MoveTowards(_cover.alpha, alpha, Time.unscaledDeltaTime / _duration);
                await UniTask.Yield(token);
            }
        }
    }
}
