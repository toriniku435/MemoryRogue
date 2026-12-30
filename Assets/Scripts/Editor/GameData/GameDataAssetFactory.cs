using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace ToriStudio.MemoryRogue.Editor.GameData
{
    /// <summary>
    /// データ編集ウインドウの「新規作成」。保存先を尋ねてアセットを作り、ID を決め、カタログに載せる。
    /// ID はアセット名と同じにする（どのデータもその約束で、ローカライズのキーもそれを使う）。
    /// </summary>
    internal static class GameDataAssetFactory
    {
        private const string FallbackFolder = "Assets/ScriptableObjects";
        private const string IdProperty = "_id";

        // 保存先は、同じ型のアセットが一番多いフォルダ。無ければカテゴリの、それも無ければ ScriptableObjects
        public static ScriptableObject Create(Type type, IReadOnlyList<ScriptableObject> categoryAssets)
        {
            string folder = MostCommonFolder(categoryAssets.Where(asset => asset.GetType() == type))
                ?? MostCommonFolder(categoryAssets)
                ?? FallbackFolder;
            string path = EditorUtility.SaveFilePanelInProject(
                $"{type.Name} を新規作成",
                "New" + type.Name,
                "asset",
                "アセットの名前が ID になります。",
                folder);
            if (string.IsNullOrEmpty(path)) return null;

            var asset = ScriptableObject.CreateInstance(type);
            AssetDatabase.CreateAsset(asset, path);
            SetId(asset, Path.GetFileNameWithoutExtension(path));
            foreach (var catalog in GameDataCatalogHelper.CatalogsFor(asset))
            {
                GameDataCatalogHelper.Add(catalog, asset);
            }
            AssetDatabase.SaveAssets();
            return asset;
        }

        private static void SetId(ScriptableObject asset, string id)
        {
            var serialized = new SerializedObject(asset);
            SerializedProperty property = serialized.FindProperty(IdProperty);
            if (property == null || property.propertyType != SerializedPropertyType.String) return;
            property.stringValue = id;
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }

        private static string MostCommonFolder(IEnumerable<ScriptableObject> assets)
        {
            return assets
                .Select(asset => Path.GetDirectoryName(AssetDatabase.GetAssetPath(asset))?.Replace(
                    Path.DirectorySeparatorChar,
                    '/'))
                .Where(folder => !string.IsNullOrEmpty(folder) && folder.StartsWith("Assets", StringComparison.Ordinal))
                .GroupBy(folder => folder)
                .OrderByDescending(group => group.Count())
                .Select(group => group.Key)
                .FirstOrDefault();
        }
    }
}
