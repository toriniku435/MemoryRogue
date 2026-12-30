using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;
using ToriStudio.MemoryRogue.Foundation.GameData;

namespace ToriStudio.MemoryRogue.Editor.GameData
{
    /// <summary>
    /// データ編集ウインドウの1カテゴリ（名前・並び順・対象の型）と、カテゴリの見つけ方・アセットの集め方。
    /// カテゴリはコードに並べず、DataCategoryAttribute と IGameDataCategoryProvider から毎回組み立てる。
    /// </summary>
    internal sealed class GameDataCategory
    {
        public string Label { get; }

        public int Order { get; }

        public IReadOnlyList<Type> Types { get; }

        private GameDataCategory(string label, int order, IReadOnlyList<Type> types)
        {
            Label = label;
            Order = order;
            Types = types;
        }

        public static List<GameDataCategory> FindAll()
        {
            var entries = new List<(string Label, int Order, Type Type)>();
            foreach (Type type in TypeCache.GetTypesWithAttribute<DataCategoryAttribute>())
            {
                foreach (DataCategoryAttribute attribute in type.GetCustomAttributes(
                    typeof(DataCategoryAttribute),
                    false))
                {
                    entries.Add((attribute.Label, attribute.Order, type));
                }
            }
            foreach (Type type in TypeCache.GetTypesDerivedFrom<IGameDataCategoryProvider>())
            {
                if (type.IsAbstract) continue;
                var provider = (IGameDataCategoryProvider)Activator.CreateInstance(type);
                entries.Add((provider.Label, provider.Order, provider.AssetType));
            }

            return entries
                .GroupBy(entry => entry.Label)
                .Select(group => new GameDataCategory(
                    group.Key,
                    group.Min(entry => entry.Order),
                    group.Select(entry => entry.Type).Distinct().ToList()))
                .OrderBy(category => category.Order)
                .ThenBy(category => category.Label, StringComparer.Ordinal)
                .ToList();
        }

        // 抽象型には t: で探せないので、派生の具体型ごとに探して型で確かめる
        public List<ScriptableObject> LoadAssets()
        {
            var paths = new HashSet<string>();
            var assets = new List<ScriptableObject>();
            foreach (Type type in Types)
            {
                foreach (Type concrete in ConcreteTypesOf(type))
                {
                    foreach (string guid in AssetDatabase.FindAssets("t:" + concrete.Name))
                    {
                        string path = AssetDatabase.GUIDToAssetPath(guid);
                        if (!paths.Add(path)) continue;
                        var asset = AssetDatabase.LoadAssetAtPath<ScriptableObject>(path);
                        if (asset != null && type.IsInstanceOfType(asset))
                        {
                            assets.Add(asset);
                        }
                    }
                }
            }
            return assets
                .OrderBy(asset => asset.GetType().Name, StringComparer.Ordinal)
                .ThenBy(DisplayNameOf, StringComparer.Ordinal)
                .ToList();
        }

        // 作れる型（抽象型を除く）。「新規作成」の候補
        public List<Type> CreatableTypes()
        {
            return Types.SelectMany(ConcreteTypesOf).Distinct()
                .OrderBy(type => type.Name, StringComparer.Ordinal)
                .ToList();
        }

        public static string DisplayNameOf(ScriptableObject asset)
        {
            return asset is GameDataAsset gameData ? gameData.DisplayName : asset.name;
        }

        private IEnumerable<Type> ConcreteTypesOf(Type type)
        {
            if (!type.IsAbstract)
            {
                yield return type;
            }
            foreach (Type derived in TypeCache.GetTypesDerivedFrom(type))
            {
                if (!derived.IsAbstract && !derived.IsGenericTypeDefinition)
                {
                    yield return derived;
                }
            }
        }
    }
}
