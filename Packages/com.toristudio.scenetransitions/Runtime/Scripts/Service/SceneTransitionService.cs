using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace ToriStudio.SceneTransitions
{
    /// <summary>
    /// SceneTransitionFacade の中身。覆う→読み込む→シーンに入る（ISceneEnterHook）のを待つ→外す→OnRevealed を伝える、の順で進める。
    /// 入り方は差し込まれた ISceneEnterHook に任せ、ここは順番と、覆ったまま止めないことだけを受け持つ（途中で失敗しても、覆いは必ず外しにいく）
    /// </summary>
    internal sealed class SceneTransitionService
    {
        private readonly SceneTransitionCover _cover;
        private readonly ISceneEnterHook _hook;
        private bool _isTransitioning;

        public SceneTransitionService(ISceneTransitionHandle handle, ISceneEnterHook hook)
        {
            _cover = new SceneTransitionCover(handle);
            _hook = hook;
        }

        public UniTask LoadSceneAsync(SceneTransitionData data, CancellationToken token)
        {
            if (data == null)
            {
                Debug.LogError("遷移先のデータが null です");
                return UniTask.CompletedTask;
            }

            if (_isTransitioning)
            {
                Debug.LogError("別のシーン遷移処理中です。");
                return UniTask.CompletedTask;
            }
            return RunGuardedAsync(data, token);
        }

        private async UniTask RunGuardedAsync(SceneTransitionData data, CancellationToken token)
        {
            _isTransitioning = true;
            try
            {
                await RunAsync(data, token);
            }
            catch (OperationCanceledException)
            {
            }
            catch (Exception ex)
            {
                Debug.LogException(ex);
            }
            finally
            {
                _isTransitioning = false;
            }
        }

        private async UniTask RunAsync(SceneTransitionData data, CancellationToken token)
        {
            await _cover.ShowAsync(token);

            var scene = default(Scene);
            var entering = UniTask.CompletedTask;
            try
            {
                using (_hook.BeginLoad(data))
                {
                    await LoadSceneCoreAsync(data.Destination, loaded =>
                    {
                        scene = loaded;
                        entering = EnterSceneAsync(loaded, data, token).Preserve();
                    }, token);
                }
            }
            // 読み込む前の失敗なら元の画面に留まり、読み込んだ後の失敗（後片付け）ならそのまま入り終わるのを待つ
            catch (Exception exception) when (!token.IsCancellationRequested)
            {
                Debug.LogException(exception);
            }
            await WaitEnteredAsync(entering, token);

            await _cover.HideAsync(token);
            NotifyRevealed(scene);
        }

        // completed は新しいシーンが有効になったフレーム（Awake の後、どの Start よりも前）に来る
        private async UniTask LoadSceneCoreAsync(string sceneName, Action<Scene> onActivated, CancellationToken token)
        {
            var operation = SceneManager.LoadSceneAsync(sceneName);
            if (operation == null) return;

            operation.completed += _ => onActivated.Invoke(SceneManager.GetActiveScene());

            while (!operation.isDone)
            {
                // LoadSceneAsync の progress は、有効化を待つ間 0.9 で止まる
                _cover.SetProgress(operation.progress / 0.9f);
                await UniTask.Yield(PlayerLoopTiming.Update, token);
            }
        }

        private async UniTask WaitEnteredAsync(UniTask entering, CancellationToken token)
        {
            while (!entering.Status.IsCompleted())
            {
                _cover.SetProgress(1f);
                await UniTask.Yield(PlayerLoopTiming.Update, token);
            }
        }

        // 入る処理の例外はここで受けてログに出す（覆ったまま止めない）
        private async UniTask EnterSceneAsync(Scene scene, SceneTransitionData data, CancellationToken token)
        {
            try
            {
                await _hook.EnterAsync(scene, data, token);
            }
            catch (OperationCanceledException)
            {
            }
            catch (Exception exception)
            {
                Debug.LogException(exception);
            }
        }

        private void NotifyRevealed(Scene scene)
        {
            if (!scene.IsValid()) return;
            try
            {
                _hook.OnRevealed(scene);
            }
            catch (Exception exception)
            {
                Debug.LogException(exception);
            }
        }
    }
}
