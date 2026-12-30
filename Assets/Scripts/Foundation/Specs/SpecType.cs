using System;
using System.Collections.Generic;
using System.Reflection;

namespace ToriStudio.MemoryRogue.Foundation.Specs
{
    /// <summary>
    /// コンストラクタの引数の種類。
    /// </summary>
    public enum SpecParameterKind
    {
        Int,
        Asset,
        Rows,
    }

    /// <summary>
    /// コンストラクタの引数1つ分の宣言（Inspector の欄と、Spec の値の並び方）
    /// </summary>
    public sealed class SpecParameter
    {
        public SpecParameterKind Kind { get; }
        public string Label { get; }
        public Type AssetType { get; }
        public int Min { get; }
        public int Max { get; }
        public int Default { get; }
        public IReadOnlyList<string> Columns { get; }

        internal SpecParameter(
            SpecParameterKind kind,
            string label,
            Type assetType,
            int min,
            int max,
            int defaultValue,
            IReadOnlyList<string> columns)
        {
            Kind = kind;
            Label = label;
            AssetType = assetType;
            Min = min;
            Max = max;
            Default = defaultValue;
            Columns = columns ?? Array.Empty<string>();
        }
    }

    /// <summary>
    /// Spec から作れる型1つ分（ID、メニュー名、コンストラクタと引数の宣言）
    /// </summary>
    public sealed class SpecType
    {
        public string Id { get; }
        public string Label { get; }
        public Type Type { get; }
        public IReadOnlyList<SpecParameter> Parameters { get; }
        public int ScalarIntCount { get; }
        public int ScalarAssetCount { get; }
        public SpecParameter Rows { get; }
        internal ConstructorInfo Constructor { get; }

        internal SpecType(
            string id,
            string label,
            Type type,
            ConstructorInfo constructor,
            IReadOnlyList<SpecParameter> parameters)
        {
            Id = id;
            Label = label;
            Type = type;
            Constructor = constructor;
            Parameters = parameters;
            foreach (var parameter in parameters)
            {
                if (parameter.Kind == SpecParameterKind.Int)
                {
                    ScalarIntCount++;
                }
                else if (parameter.Kind == SpecParameterKind.Asset)
                {
                    ScalarAssetCount++;
                }
                else
                {
                    Rows = parameter;
                }
            }
        }

        public int ExpectedValueCount(int rowCount)
        {
            return ScalarIntCount + (Rows != null ? rowCount * Rows.Columns.Count : 0);
        }
    }
}
