using System;
using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;
using ToriStudio.MemoryRogue.Foundation.GameData;
using Object = UnityEngine.Object;

namespace ToriStudio.MemoryRogue.Foundation.AssetLoading
{
    /// <summary>
    /// 常駐させない重いアセット（AssetReference）を Addressables から読み、Dispose まで持つ。データアセットを渡せば、それが申告した参照をすべて読む。
    /// シーンごとに1つで、それで作った View がシーンと一緒に消えるので、シーンを出るときより早くは解放しない。読めなかったものは Get が null を返す。
    /// </summary>
    public sealed class AssetLoader : IDisposable
    {
        private readonly Dictionary<string, AsyncOperationHandle> _handles = new Dictionary<string, AsyncOperationHandle>();
        private bool _isDisposed;

        public UniTask LoadAsync(GameDataAsset asset, CancellationToken token)
        {
            return LoadAsync(new[] { asset }, token);
        }

        public UniTask LoadAsync(IEnumerable<GameDataAsset> assets, CancellationToken token)
        {
            var list = new AssetReferenceList();
            foreach (var asset in assets)
            {
                if (asset != null)
                {
                    asset.AddAssetReferences(list);
                }
            }
            return LoadListAsync(list, token);
        }

        public UniTask LoadAsync<T>(AssetReferenceT<T> reference, CancellationToken token) where T : Object
        {
            var list = new AssetReferenceList();
            list.Add(reference);
            return LoadListAsync(list, token);
        }

        public T Get<T>(AssetReferenceT<T> reference) where T : Object
        {
            if (!IsSet(reference) || !_handles.TryGetValue(KeyOf(reference), out var handle)) return null;
            return handle.IsValid() && handle.Status == AsyncOperationStatus.Succeeded ? handle.Result as T : null;
        }

        public void Dispose()
        {
            if (_isDisposed) return;
            _isDisposed = true;
            foreach (var handle in _handles.Values)
            {
                if (handle.IsValid())
                {
                    Addressables.Release(handle);
                }
            }
            _handles.Clear();
        }

        // 読み込み済み・読み込み中のものは読み直さず、同じハンドルを待つ
        private async UniTask LoadListAsync(AssetReferenceList list, CancellationToken token)
        {
            if (_isDisposed) throw new ObjectDisposedException(nameof(AssetLoader));

            var loads = new List<UniTask>();
            for (int i = 0; i < list.Count; i++)
            {
                var reference = list.ReferenceAt(i);
                if (!IsSet(reference)) continue;
                string key = KeyOf(reference);
                if (!_handles.TryGetValue(key, out var handle))
                {
                    handle = list.LoadAt(i);
                    _handles.Add(key, handle);
                }
                loads.Add(handle.Task.AsUniTask());
            }

            await UniTask.WhenAll(loads).AttachExternalCancellation(token);
            if (_isDisposed) throw new OperationCanceledException(token);
        }

        private bool IsSet(AssetReference reference)
        {
            return reference != null && reference.RuntimeKeyIsValid();
        }

        // サブアセット（スプライトなど）も別のものとして持つ
        private string KeyOf(AssetReference reference)
        {
            return reference.RuntimeKey.ToString();
        }
    }
}
