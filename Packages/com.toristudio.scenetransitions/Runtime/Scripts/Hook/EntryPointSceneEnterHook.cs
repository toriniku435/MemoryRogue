using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.SceneManagement;
using Object = UnityEngine.Object;

namespace ToriStudio.SceneTransitions
{
    /// <summary>
    /// 既定の入り方: 読み込んだシーンにただ1つある入口（SceneEntryPoint&lt;TData&gt;）にデータを渡して起動し、見えたら OnRevealed を伝える。
    /// 入口が無い・2つ以上ある・型が合わないシーンには入らない（エラーをログに出す）
    /// </summary>
    public sealed class EntryPointSceneEnterHook : ISceneEnterHook
    {
        // 遷移は同時に1つなので、覆いが外れたときに伝える相手は直前に入った1つだけ
        private Scene _enteredScene;
        private ISceneEntryPoint _enteredEntry;

        public IDisposable BeginLoad(SceneTransitionData data) => null;

        public UniTask EnterAsync(Scene scene, SceneTransitionData data, CancellationToken token)
        {
            _enteredScene = default;
            _enteredEntry = null;

            var entry = FindEntry(scene);
            if (entry == null) return UniTask.CompletedTask;

            if (!entry.Accepts(data))
            {
                Debug.LogError(
                    $"{scene.name} の入口（{entry.GetType().Name}）は {data.GetType().Name} を受け取れません",
                    entry as Object);
                return UniTask.CompletedTask;
            }

            _enteredScene = scene;
            _enteredEntry = entry;
            return entry.EnterAsync(data, token);
        }

        public void OnRevealed(Scene scene)
        {
            if (_enteredEntry == null || _enteredScene != scene) return;
            // 入口のシーンがもう破棄されていれば（覆っている間に次の遷移が始まったなど）伝えない
            if (_enteredEntry is Object unityObject && unityObject == null) return;
            _enteredEntry.OnRevealed();
        }

        // FindObjectsByType はインタフェースを直接探せず、DontDestroyOnLoad を含む全シーンから探すので、MonoBehaviour からそのシーンのものに絞る
        private ISceneEntryPoint FindEntry(Scene scene)
        {
            ISceneEntryPoint entry = null;

            foreach (var behaviour in Object.FindObjectsByType<MonoBehaviour>(
                FindObjectsInactive.Exclude,
                FindObjectsSortMode.None))
            {
                if (behaviour.gameObject.scene != scene) continue;
                if (behaviour is not ISceneEntryPoint candidate) continue;

                if (entry != null)
                {
                    Debug.LogError($"{scene.name} に入口（ISceneEntryPoint）が複数あります。1つにしてください", behaviour);
                    return null;
                }

                entry = candidate;
            }

            if (entry == null)
            {
                Debug.LogError($"{scene.name} に入口（ISceneEntryPoint）がありません");
            }
            return entry;
        }
    }
}
