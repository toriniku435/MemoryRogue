using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;
using ToriStudio.MemoryRogue.Foundation.GameData;

namespace ToriStudio.MemoryRogue.Foundation.MasterData
{
    /// <summary>
    /// 1つの概念（カード・敵…）のマスターデータの一覧。MasterDataManager が型ごとに持つ。
    /// 型を見ずに持てるようにする非ジェネリックの土台。
    /// </summary>
    [DataCategory("カタログ", 110)]
    public abstract class MasterDataCatalog : GameDataAsset
    {
        public abstract Type DataType { get; }
    }

    /// <summary>
    /// 1つの概念のマスターデータの一覧。常駐する GameBoot.prefab から参照されるので、載っているものはシーンを切り替えても解放されない。
    /// </summary>
    public abstract class MasterDataCatalog<T> : MasterDataCatalog where T : ScriptableObject, IMasterData
    {
        [SerializeField, FormerlySerializedAs("_cards")] private T[] _items = new T[0];

        private Dictionary<string, T> _byId;

        public override Type DataType => typeof(T);

        public IReadOnlyList<T> Items => _items ?? new T[0];

        // 消した・名前を変えたもののセーブを読んだときは null
        public T Find(string id)
        {
            if (string.IsNullOrEmpty(id)) return null;
            if (_byId == null)
            {
                _byId = new Dictionary<string, T>();
                foreach (var item in Items)
                {
                    if (item != null && !string.IsNullOrEmpty(item.Id))
                    {
                        _byId[item.Id] = item;
                    }
                }
            }
            return _byId.TryGetValue(id, out var found) ? found : null;
        }
    }
}
