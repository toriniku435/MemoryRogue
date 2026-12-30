using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.SceneManagement;
using VContainer;
using VContainer.Unity;
using ToriStudio.SceneTransitions;

namespace ToriStudio.Framework2D.VContainer
{
    /// <summary>
    /// VContainer のスコープを持つシーンへの入り方（遷移パッケージの ISceneEnterHook）。読み込みの間は、遷移データ（SceneTransitionData として）と知らせる先（ISceneEnterReceiver）を VContainer の追加登録に積む。
    /// 入るのはシーンのスコープ自身（SceneEnterSequence）で、このフックは入り終わった知らせを待つだけ。シーンの型もスコープの型も知らない。
    /// スコープが組み上がらなかったら（シーンにスコープが無い）、知らせは来ないので待たずにエラーにする
    /// </summary>
    public sealed class LifetimeScopeSceneEnterHook : ISceneEnterHook, ISceneEnterReceiver
    {
        // 遷移は同時に1つなので、持つのは今の遷移の分だけ
        private bool _isScopeBuilt;
        private UniTaskCompletionSource _entered;
        private Action _onRevealed;

        public IDisposable BeginLoad(SceneTransitionData data)
        {
            _isScopeBuilt = false;
            _entered = new UniTaskCompletionSource();
            _onRevealed = null;
            return LifetimeScope.Enqueue(builder => ConfigureScope(builder, data));
        }

        public async UniTask EnterAsync(Scene scene, SceneTransitionData data, CancellationToken token)
        {
            if (!_isScopeBuilt)
            {
                Debug.LogError($"{scene.name} にシーンのスコープ（LifetimeScope）がありません");
                return;
            }

            await _entered.Task.AttachExternalCancellation(token);
        }

        public void OnRevealed(Scene scene)
        {
            _onRevealed?.Invoke();
        }

        void ISceneEnterReceiver.Begin(Action onRevealed)
        {
            _onRevealed = onRevealed;
        }

        void ISceneEnterReceiver.Complete()
        {
            _entered.TrySetResult();
        }

        void ISceneEnterReceiver.Fail(Exception exception)
        {
            _entered.TrySetException(exception);
        }

        void ISceneEnterReceiver.Cancel()
        {
            _entered.TrySetCanceled();
        }

        // 読み込み中に組み上がるスコープ（新しいシーンのもの）に積む。シーンの型に直すのはスコープの側なので、データは SceneTransitionData のまま
        internal void ConfigureScope(IContainerBuilder builder, SceneTransitionData data)
        {
            builder.RegisterInstance(data);
            builder.RegisterInstance<ISceneEnterReceiver>(this);
            builder.RegisterBuildCallback(_ => _isScopeBuilt = true);
        }
    }
}
