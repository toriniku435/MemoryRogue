using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using UnityEngine;
using Object = UnityEngine.Object;

namespace ToriStudio.MemoryRogue.Foundation.Specs
{
    /// <summary>
    /// 基底型ごとに、[SpecId] の付いた派生型を集めて ID で引けるようにし、Spec からインスタンスを作る。
    /// 宣言の誤り（ID の重複、印の無い引数など）は DefinitionErrors に溜め、該当する型は登録しない（SpecRegistryTests が見る）
    /// </summary>
    public static class SpecRegistry
    {
        /// <summary>
        /// 基底型1つ分の、ID から型への表。
        /// </summary>
        private sealed class Entry
        {
            public readonly Dictionary<string, SpecType> ById = new Dictionary<string, SpecType>();
            public readonly List<SpecType> Types = new List<SpecType>();
            public readonly List<string> Errors = new List<string>();
        }

        private static readonly Dictionary<Type, Entry> Entries = new Dictionary<Type, Entry>();

        public static IReadOnlyList<SpecType> TypesOf(Type baseType) => GetEntry(baseType).Types;

        public static IReadOnlyList<string> DefinitionErrors(Type baseType) => GetEntry(baseType).Errors;

        public static SpecType Find(Type baseType, string id)
        {
            if (string.IsNullOrEmpty(id)) return null;
            return GetEntry(baseType).ById.TryGetValue(id, out var type) ? type : null;
        }

        // 空の Spec なら null。不正ならエラーを出して null
        public static T Create<T>(Spec spec) where T : class
        {
            if (spec == null || spec.IsEmpty) return null;

            var error = Validate(typeof(T), spec);
            if (error != null)
            {
                Debug.LogError($"Spec を作れません: {error}");
                return null;
            }

            var type = Find(typeof(T), spec.Id);
            return (T)type.Constructor.Invoke(BuildArguments(type, spec));
        }

        // 問題が無ければ null、あれば理由
        public static string Validate(Type baseType, Spec spec)
        {
            if (spec == null || spec.IsEmpty) return null;

            var type = Find(baseType, spec.Id);
            if (type == null) return $"ID '{spec.Id}' の {baseType.Name} がありません";

            var assets = spec.Assets;
            if (assets.Length < type.ScalarAssetCount) return $"{spec.Id}: アセットが {type.ScalarAssetCount} 個要るのに {assets.Length} 個です";
            int rowCount = assets.Length - type.ScalarAssetCount;
            if (type.Rows == null && rowCount > 0) return $"{spec.Id}: アセットが {rowCount} 個多いです";

            int expected = type.ExpectedValueCount(rowCount);
            if (spec.Values.Length != expected) return $"{spec.Id}: 値が {expected} 個要るのに {spec.Values.Length} 個です";

            int assetIndex = 0;
            foreach (var parameter in type.Parameters)
            {
                if (parameter.Kind == SpecParameterKind.Int) continue;
                int count = parameter.Kind == SpecParameterKind.Asset ? 1 : rowCount;
                for (int i = 0; i < count; i++, assetIndex++)
                {
                    var asset = assets[assetIndex];
                    if (asset != null && !parameter.AssetType.IsInstanceOfType(asset))
                    {
                        return $"{spec.Id}: {parameter.Label} に {parameter.AssetType.Name} ではない {asset.GetType().Name} が入っています";
                    }
                }
            }
            return null;
        }

        private static object[] BuildArguments(SpecType type, Spec spec)
        {
            var values = spec.Values;
            var assets = spec.Assets;
            var args = new object[type.Parameters.Count];
            int valueIndex = 0;
            int assetIndex = 0;
            for (int i = 0; i < args.Length; i++)
            {
                var parameter = type.Parameters[i];
                switch (parameter.Kind)
                {
                    case SpecParameterKind.Int:
                        args[i] = values[valueIndex++];
                        break;
                    case SpecParameterKind.Asset:
                        args[i] = assets[assetIndex++];
                        break;
                    default:
                        int rowCount = assets.Length - type.ScalarAssetCount;
                        int columns = parameter.Columns.Count;
                        var rows = new SpecRow[rowCount];
                        for (int r = 0; r < rowCount; r++)
                        {
                            var rowValues = new int[columns];
                            Array.Copy(values, type.ScalarIntCount + r * columns, rowValues, 0, columns);
                            rows[r] = new SpecRow(assets[type.ScalarAssetCount + r], rowValues);
                        }
                        args[i] = rows;
                        break;
                }
            }
            return args;
        }

        private static Entry GetEntry(Type baseType)
        {
            if (Entries.TryGetValue(baseType, out var entry)) return entry;

            entry = new Entry();
            var candidates = baseType.Assembly.GetTypes()
                .Where(t => !t.IsAbstract && baseType.IsAssignableFrom(t))
                .Select(t => (Type: t, Attribute: t.GetCustomAttribute<SpecIdAttribute>()))
                .Where(c => c.Attribute != null)
                .OrderBy(c => c.Attribute.Label, StringComparer.Ordinal);

            foreach (var (type, attribute) in candidates)
            {
                var specType = BuildType(type, attribute, entry.Errors);
                if (specType == null) continue;
                if (entry.ById.ContainsKey(specType.Id))
                {
                    entry.Errors.Add($"{type.FullName}: ID '{specType.Id}' が {entry.ById[specType.Id].Type.FullName} と重複しています");
                    continue;
                }
                entry.ById.Add(specType.Id, specType);
                entry.Types.Add(specType);
            }

            Entries.Add(baseType, entry);
            return entry;
        }

        private static SpecType BuildType(Type type, SpecIdAttribute attribute, List<string> errors)
        {
            var constructors = type.GetConstructors(BindingFlags.Public | BindingFlags.Instance);
            if (constructors.Length != 1)
            {
                errors.Add($"{type.FullName}: public なコンストラクタが {constructors.Length} 個あります（1個にする）");
                return null;
            }

            var constructor = constructors[0];
            var parameters = new List<SpecParameter>();
            var infos = constructor.GetParameters();
            for (int i = 0; i < infos.Length; i++)
            {
                var parameter = BuildParameter(type, infos[i], i == infos.Length - 1, errors);
                if (parameter == null) return null;
                parameters.Add(parameter);
            }
            return new SpecType(attribute.Id, attribute.Label, type, constructor, parameters);
        }

        private static SpecParameter BuildParameter(Type owner, ParameterInfo info, bool isLast, List<string> errors)
        {
            var intAttribute = info.GetCustomAttribute<SpecIntAttribute>();
            if (intAttribute != null)
            {
                if (info.ParameterType == typeof(int))
                {
                    return new SpecParameter(
                        SpecParameterKind.Int,
                        intAttribute.Label,
                        null,
                        intAttribute.Min,
                        intAttribute.Max,
                        intAttribute.Default,
                        null);
                }
                errors.Add($"{owner.FullName}({info.Name}): [SpecInt] は int に付ける");
                return null;
            }

            var assetAttribute = info.GetCustomAttribute<SpecAssetAttribute>();
            if (assetAttribute != null)
            {
                if (typeof(Object).IsAssignableFrom(info.ParameterType))
                {
                    return new SpecParameter(
                        SpecParameterKind.Asset,
                        assetAttribute.Label,
                        info.ParameterType,
                        0,
                        0,
                        0,
                        null);
                }
                errors.Add($"{owner.FullName}({info.Name}): [SpecAsset] は UnityEngine.Object の派生型に付ける");
                return null;
            }

            var rowsAttribute = info.GetCustomAttribute<SpecRowsAttribute>();
            if (rowsAttribute != null)
            {
                if (info.ParameterType == typeof(IReadOnlyList<SpecRow>) && isLast && typeof(Object).IsAssignableFrom(rowsAttribute.AssetType))
                {
                    return new SpecParameter(
                        SpecParameterKind.Rows,
                        rowsAttribute.Label,
                        rowsAttribute.AssetType,
                        0,
                        0,
                        0,
                        rowsAttribute.Columns);
                }
                errors.Add($"{owner.FullName}({info.Name}): [SpecRows] は最後の IReadOnlyList<SpecRow> 引数に、Object の派生型を指定して付ける");
                return null;
            }

            errors.Add($"{owner.FullName}({info.Name}): 引数に [SpecInt] / [SpecAsset] / [SpecRows] がありません");
            return null;
        }
    }
}
