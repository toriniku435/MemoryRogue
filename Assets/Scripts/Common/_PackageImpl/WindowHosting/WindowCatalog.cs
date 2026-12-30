using System;
using UnityEngine;
using ToriStudio.MemoryRogue.Common.GameData;

namespace ToriStudio.MemoryRogue.Common.PackageImpl.WindowHosting
{
    /// <summary>
    /// 生成するウインドウのプレハブの一覧（Assets/ScriptableObjects/WindowCatalog.asset。GameBoot.prefab が参照する）。
    /// シーンにウインドウを置かない代わりに、CatalogWindowPrefabLoader がここから WindowId で引き、WindowHostingFacade が生成する。
    /// </summary>
    [CreateAssetMenu(fileName = "WindowCatalog", menuName = "MemoryRogue/WindowCatalog")]
    [DataCategory("カタログ", 110)]
    public sealed class WindowCatalog : GameDataAsset
    {
        [Serializable]
        /// <summary>
        /// WindowId 1つと、そのプレハブ。
        /// </summary>
        public struct Entry
        {
            public WindowId Id;
            public GameObject Prefab;
        }

        [SerializeField] private Entry[] _entries = new Entry[0];

        public GameObject Find(WindowId id)
        {
            foreach (var entry in _entries)
            {
                if (entry.Id == id) return entry.Prefab;
            }
            return null;
        }
    }
}
