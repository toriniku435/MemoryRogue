using System;
using System.Collections.Generic;
using UnityEngine;

namespace ToriStudio.LocalData
{
    /// <summary>
    /// キーごとに1つの中身（TData）をしまうリポジトリ。キーは作るときに渡したものだけで、起動時にすべて読む。
    /// 保存名は NameOf（既定は Key_キー）、保存する形との変換は Serialize / TryDeserialize を上書きして決める。
    /// </summary>
    public abstract class DictionaryLocalDataRepository<TKey, TData> : LocalDataRepositoryBase where TData : class
    {
        private readonly List<TKey> _keys;
        private readonly Dictionary<TKey, TData> _entries = new Dictionary<TKey, TData>();

        public IReadOnlyList<TKey> Keys => _keys;

        protected DictionaryLocalDataRepository(string key, ISaveStore store, IEnumerable<TKey> keys) : base(key, store)
        {
            _keys = new List<TKey>(keys);
        }

        protected virtual string NameOf(TKey key)
        {
            return $"{Key}_{key}";
        }

        protected virtual string Serialize(TKey key, TData data)
        {
            return JsonUtility.ToJson(data);
        }

        protected virtual bool TryDeserialize(TKey key, string text, out TData data)
        {
            return LocalDataJson.TryFromJson(text, NameOf(key), out data);
        }

        public override void Load()
        {
            _entries.Clear();
            foreach (var key in _keys)
            {
                if (Store.TryRead(NameOf(key), out var text) && TryDeserialize(key, text, out var data))
                {
                    _entries[key] = data;
                }
            }
        }

        public bool TryGet(TKey key, out TData data)
        {
            return _entries.TryGetValue(key, out data);
        }

        // 書き出すのは Save
        public void Set(TKey key, TData data)
        {
            if (!_keys.Contains(key)) throw new ArgumentException($"{Key} にキー {key} はありません");
            if (data == null) throw new ArgumentNullException(nameof(data));
            _entries[key] = data;
        }

        public void Save(TKey key)
        {
            if (!_entries.TryGetValue(key, out var data)) return;
            Store.Write(NameOf(key), Serialize(key, data));
        }

        public void Delete(TKey key)
        {
            _entries.Remove(key);
            Store.Delete(NameOf(key));
        }
    }
}
