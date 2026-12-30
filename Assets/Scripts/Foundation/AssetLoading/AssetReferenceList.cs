using System;
using System.Collections.Generic;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;
using Object = UnityEngine.Object;

namespace ToriStudio.MemoryRogue.Foundation.AssetLoading
{
    /// <summary>
    /// データアセットが AddAssetReferences で申告する、読むべき AssetReference の一覧（AssetLoader が読む）。
    /// Add が型引数を持つので、読む型はここで決まる（実行時に型を組み立てないので、IL2CPP でも事前にコードができる）。
    /// </summary>
    public sealed class AssetReferenceList
    {
        private readonly List<AssetReference> _references = new List<AssetReference>();
        private readonly List<Func<AsyncOperationHandle>> _loads = new List<Func<AsyncOperationHandle>>();

        // 未設定も含む（申告漏れのテストが見る）
        public IReadOnlyList<AssetReference> References => _references;

        internal int Count => _references.Count;

        public void Add<T>(AssetReferenceT<T> reference) where T : Object
        {
            if (reference == null) return;
            _references.Add(reference);
            // データアセットの参照はシーンをまたいで使い回すが、AssetReference.LoadAssetAsync は1回しか読めないので、キーで読む
            _loads.Add(() => Addressables.LoadAssetAsync<T>(reference.RuntimeKey));
        }

        internal AssetReference ReferenceAt(int index) => _references[index];

        internal AsyncOperationHandle LoadAt(int index) => _loads[index].Invoke();
    }
}
