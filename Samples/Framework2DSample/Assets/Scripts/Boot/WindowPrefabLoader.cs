using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;
using ToriStudio.WindowHosting;

namespace Framework2DSample
{
    /// <summary>
    /// どの初期化データがどのプレハブか。ウインドウを足したらここに1行足す。
    /// 数が増えたら、一覧のアセットや Addressables から引くローダーに差し替える
    /// </summary>
    public sealed class WindowPrefabLoader : IWindowPrefabLoader
    {
        private readonly GameObject _resultWindow;

        public WindowPrefabLoader(GameObject resultWindow)
        {
            _resultWindow = resultWindow;
        }

        public UniTask<GameObject> LoadAsync(WindowInitDataBase data, CancellationToken token)
        {
            return UniTask.FromResult(data is ResultWindowInitData ? _resultWindow : null);
        }

        public void Release(WindowInitDataBase data, GameObject prefab)
        {
        }
    }
}
