using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace ToriStudio.SceneTransitions
{
    /// <summary>
    /// 覆いの表示（ISceneTransitionHandle）の呼び出し口。表示が無ければ何もしない。
    /// 表示が例外を投げてもログに出すだけにして、見た目の失敗で遷移を止めない（token の取り消しだけは、遷移の終わりとして通す）。
    /// </summary>
    internal sealed class SceneTransitionCover
    {
        private readonly ISceneTransitionHandle _handle;
        private bool _isProgressBroken;

        public SceneTransitionCover(ISceneTransitionHandle handle)
        {
            _handle = handle;
        }

        public async UniTask ShowAsync(CancellationToken token)
        {
            _isProgressBroken = false;
            if (_handle == null) return;
            try
            {
                await _handle.ShowAsync(token);
            }
            catch (Exception exception) when (!token.IsCancellationRequested)
            {
                Debug.LogException(exception);
            }
        }

        // 毎フレーム呼ばれるので、一度失敗したらその遷移の間は呼ばない（同じログで埋めない）
        public void SetProgress(float progress)
        {
            if (_handle == null || _isProgressBroken) return;
            try
            {
                _handle.SetProgress(progress);
            }
            catch (Exception exception)
            {
                _isProgressBroken = true;
                Debug.LogException(exception);
            }
        }

        public async UniTask HideAsync(CancellationToken token)
        {
            if (_handle == null) return;
            try
            {
                await _handle.HideAsync(token);
            }
            catch (Exception exception) when (!token.IsCancellationRequested)
            {
                Debug.LogException(exception);
            }
        }
    }
}
