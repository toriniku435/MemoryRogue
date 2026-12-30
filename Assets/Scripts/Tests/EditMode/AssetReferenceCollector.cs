using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;
using UnityEngine.AddressableAssets;
using Object = UnityEngine.Object;

namespace ToriStudio.MemoryRogue.Tests.EditMode
{
    /// <summary>
    /// アセットの直列化されるフィールドから AssetReference を集める（テスト用）。データアセットの AddAssetReferences の申告漏れを、これと突き合わせて見つける。
    /// 見るのは AssetReference のフィールド、その配列・List、[Serializable] なクラス・構造体の中まで。別のアセット（UnityEngine.Object）の先はたどらない（申告もそのアセットの分だけなので）
    /// </summary>
    internal static class AssetReferenceCollector
    {
        // 型ごとに、AssetReference を含みうるフィールドだけを覚えておく（それ以外の値は読まない）
        private static readonly Dictionary<Type, FieldInfo[]> FieldsByType = new Dictionary<Type, FieldInfo[]>();

        public static List<AssetReference> Collect(object target)
        {
            var found = new List<AssetReference>();
            CollectFrom(target, found);
            return found;
        }

        private static void CollectFrom(object target, List<AssetReference> found)
        {
            if (target == null) return;
            foreach (var field in FieldsOf(target.GetType()))
            {
                CollectValue(field.GetValue(target), found);
            }
        }

        private static void CollectValue(object value, List<AssetReference> found)
        {
            switch (value)
            {
                case null:
                    return;
                case AssetReference reference:
                    found.Add(reference);
                    return;
                case IList list:
                    foreach (var item in list)
                    {
                        CollectValue(item, found);
                    }
                    return;
                default:
                    CollectFrom(value, found);
                    return;
            }
        }

        private static FieldInfo[] FieldsOf(Type type)
        {
            if (FieldsByType.TryGetValue(type, out var cached)) return cached;
            var fields = new List<FieldInfo>();
            foreach (var field in SerializedFields(type))
            {
                if (MayContainReference(field.FieldType, new HashSet<Type>()))
                {
                    fields.Add(field);
                }
            }
            var result = fields.ToArray();
            FieldsByType[type] = result;
            return result;
        }

        // Unity が直列化するフィールド（public か [SerializeField]、[NonSerialized] でない）。基底の private も見る
        private static IEnumerable<FieldInfo> SerializedFields(Type type)
        {
            const BindingFlags flags = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.DeclaredOnly;
            for (var current = type; current != null && current != typeof(Object) && current != typeof(object); current = current.BaseType)
            {
                foreach (var field in current.GetFields(flags))
                {
                    if (field.IsNotSerialized) continue;
                    if (field.IsPublic || field.IsDefined(typeof(SerializeField), false))
                    {
                        yield return field;
                    }
                }
            }
        }

        private static bool MayContainReference(Type type, HashSet<Type> visiting)
        {
            if (typeof(AssetReference).IsAssignableFrom(type)) return true;
            if (type.IsArray) return MayContainReference(type.GetElementType(), visiting);
            if (type.IsGenericType && type.GetGenericTypeDefinition() == typeof(List<>))
            {
                return MayContainReference(type.GetGenericArguments()[0], visiting);
            }
            if (type.IsPrimitive || type.IsEnum || type == typeof(string) || typeof(Object).IsAssignableFrom(type)) return false;
            if (!type.IsDefined(typeof(SerializableAttribute), false) || !visiting.Add(type)) return false;

            foreach (var field in SerializedFields(type))
            {
                if (MayContainReference(field.FieldType, visiting)) return true;
            }
            return false;
        }
    }
}
