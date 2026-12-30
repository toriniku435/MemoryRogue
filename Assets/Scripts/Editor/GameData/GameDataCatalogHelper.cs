using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;
using ToriStudio.MemoryRogue.Foundation.MasterData;

namespace ToriStudio.MemoryRogue.Editor.GameData
{
    /// <summary>
    /// アセットを載せるべきマスターデータのカタログ（CardCatalog など）を探し、載せる。
    /// 載せ忘れたカード・敵はセーブの再開や戦闘で黙って消えるので（MasterDataCatalogTests）、作るときに一緒に載せ、消すときに外す。
    /// </summary>
    internal static class GameDataCatalogHelper
    {
        private const string ItemsProperty = "_items";

        public static List<MasterDataCatalog> CatalogsFor(ScriptableObject asset)
        {
            var catalogs = new List<MasterDataCatalog>();
            foreach (var type in TypeCache.GetTypesDerivedFrom<MasterDataCatalog>().Where(type => !type.IsAbstract))
            {
                foreach (string guid in AssetDatabase.FindAssets("t:" + type.Name))
                {
                    var catalog = AssetDatabase.LoadAssetAtPath<MasterDataCatalog>(AssetDatabase.GUIDToAssetPath(guid));
                    if (catalog != null && catalog.DataType.IsInstanceOfType(asset) && !catalogs.Contains(catalog))
                    {
                        catalogs.Add(catalog);
                    }
                }
            }
            return catalogs;
        }

        public static bool Contains(MasterDataCatalog catalog, ScriptableObject asset)
        {
            SerializedProperty items = new SerializedObject(catalog).FindProperty(ItemsProperty);
            return Enumerable.Range(
                0,
                items.arraySize).Any(i => items.GetArrayElementAtIndex(i).objectReferenceValue == asset);
        }

        public static void Add(MasterDataCatalog catalog, ScriptableObject asset)
        {
            if (Contains(catalog, asset)) return;
            var serialized = new SerializedObject(catalog);
            SerializedProperty items = serialized.FindProperty(ItemsProperty);
            items.arraySize++;
            items.GetArrayElementAtIndex(items.arraySize - 1).objectReferenceValue = asset;
            serialized.ApplyModifiedProperties();
            AssetDatabase.SaveAssetIfDirty(catalog);
        }

        public static void Remove(MasterDataCatalog catalog, ScriptableObject asset)
        {
            var serialized = new SerializedObject(catalog);
            SerializedProperty items = serialized.FindProperty(ItemsProperty);
            for (int i = items.arraySize - 1; i >= 0; i--)
            {
                if (items.GetArrayElementAtIndex(i).objectReferenceValue != asset) continue;
                // 参照の入った要素は DeleteArrayElementAtIndex だけだと null になって残るので、先に null にしてから消す
                items.GetArrayElementAtIndex(i).objectReferenceValue = null;
                items.DeleteArrayElementAtIndex(i);
            }
            serialized.ApplyModifiedProperties();
            AssetDatabase.SaveAssetIfDirty(catalog);
        }
    }
}
