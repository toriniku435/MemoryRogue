using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace ToriStudio.SceneTransitions
{
    /// <summary>
    /// 型付きのシーンの入口。受け取るのは TData だけで、null や違う型は既定の入り方（EntryPointSceneEnterHook）がエラーにして入らない。
    /// Accepts / EnterAsync を明示実装にして継承先に変えさせないのは、型の判定と OnEnterAsync に渡すデータを食い違わせないため。
    /// </summary>
    public abstract class SceneEntryPoint<TData> : MonoBehaviour, ISceneEntryPoint where TData : SceneTransitionData
    {
        // data: 遷移元から渡されたデータ。null にはならない
        protected abstract UniTask OnEnterAsync(TData data, CancellationToken token);

        // 覆いが外れて、画面が見えるようになった
        protected virtual void OnRevealed()
        {
        }

        bool ISceneEntryPoint.Accepts(SceneTransitionData data) => data is TData;

        UniTask ISceneEntryPoint.EnterAsync(
            SceneTransitionData data,
            CancellationToken token) => OnEnterAsync((TData)data, token);

        void ISceneEntryPoint.OnRevealed() => OnRevealed();
    }
}
