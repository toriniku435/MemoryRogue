using System;
using System.Collections.Generic;
using UnityEngine;

namespace ToriStudio.MemoryRogue.Foundation.MasterData
{
    /// <summary>
    /// マスターデータ（カード・敵…）を ID で引く入口。型で引く（Find<EnemyData>("Trojan")）。
    /// 概念ごとの一覧は MasterDataCatalog<T> の派生で、起動時に GameBoot が渡す。
    /// </summary>
    public sealed class MasterDataManager : IDisposable
    {
        private readonly Dictionary<Type, MasterDataCatalog> _catalogs = new Dictionary<Type, MasterDataCatalog>();

        // 同じ型の一覧が2つあれば、エラーを出して後のものを使う
        public void Initialize(IEnumerable<MasterDataCatalog> catalogs)
        {
            _catalogs.Clear();
            foreach (var catalog in catalogs ?? Array.Empty<MasterDataCatalog>())
            {
                if (catalog == null) continue;
                if (_catalogs.ContainsKey(catalog.DataType))
                {
                    Debug.LogError($"{catalog.DataType.Name} の一覧が2つある。{catalog.name} を使う");
                }
                _catalogs[catalog.DataType] = catalog;
            }
        }

        // 見つからない・その型の一覧が無ければ、エラーを出して null（呼ぶ側は null を飛ばすだけでよい）
        public T Find<T>(string id) where T : ScriptableObject, IMasterData
        {
            if (string.IsNullOrEmpty(id)) return null;
            if (TryFind<T>(id, out var found)) return found;
            // 一覧そのものが無いエラーは TryFind が出している
            if (!_catalogs.ContainsKey(typeof(T))) return null;
            Debug.LogError($"{typeof(T).Name} {id} が一覧に無い");
            return null;
        }

        // 見つからないもの（エラーは Find が出す）は外す
        public T[] FindAll<T>(IEnumerable<string> ids) where T : ScriptableObject, IMasterData
        {
            var found = new List<T>();
            foreach (var id in ids)
            {
                var data = Find<T>(id);
                if (data != null)
                {
                    found.Add(data);
                }
            }
            return found.ToArray();
        }

        // ID が無いことがありうる呼び手（古いセーブを読むとき）用に、無くてもエラーを出さない。
        // その型の一覧が無いのは設定の誤りなので、こちらでもエラーを出す
        public bool TryFind<T>(string id, out T data) where T : ScriptableObject, IMasterData
        {
            data = null;
            if (string.IsNullOrEmpty(id)) return false;
            if (!_catalogs.TryGetValue(typeof(T), out var catalog))
            {
                Debug.LogError($"{typeof(T).Name} の一覧が MasterDataManager に無い（GameBoot.prefab の一覧を確認）");
                return false;
            }

            data = ((MasterDataCatalog<T>)catalog).Find(id);
            return data != null;
        }

        public void Dispose()
        {
            _catalogs.Clear();
        }
    }
}
