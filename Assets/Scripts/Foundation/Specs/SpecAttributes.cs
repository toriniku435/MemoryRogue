using System;
using UnityEngine;

namespace ToriStudio.MemoryRogue.Foundation.Specs
{
    /// <summary>
    /// Spec から作れる型の印。ID はアセットに保存されるので変えない。Label は Inspector のメニューに出す名前（/ で階層）
    /// </summary>
    [AttributeUsage(AttributeTargets.Class, Inherited = false)]
    public sealed class SpecIdAttribute : Attribute
    {
        public string Id { get; }
        public string Label { get; }

        public SpecIdAttribute(string id, string label)
        {
            Id = id;
            Label = label;
        }
    }

    /// <summary>
    /// コンストラクタの int 引数。Spec の値を前から順に1つ受け取る
    /// </summary>
    [AttributeUsage(AttributeTargets.Parameter)]
    public sealed class SpecIntAttribute : Attribute
    {
        public string Label { get; }
        public int Min { get; set; } = int.MinValue;
        public int Max { get; set; } = int.MaxValue;
        public int Default { get; set; }

        public SpecIntAttribute(string label)
        {
            Label = label;
        }
    }

    /// <summary>
    /// コンストラクタのアセット引数（UnityEngine.Object の派生型）。Spec のアセットを前から順に1つ受け取る
    /// </summary>
    [AttributeUsage(AttributeTargets.Parameter)]
    public sealed class SpecAssetAttribute : Attribute
    {
        public string Label { get; }

        public SpecAssetAttribute(string label)
        {
            Label = label;
        }
    }

    /// <summary>
    /// コンストラクタの IReadOnlyList<SpecRow> 引数（最後の引数に限る）。残りのアセット1つと int を Columns の数ずつ、1行として受け取る
    /// </summary>
    [AttributeUsage(AttributeTargets.Parameter)]
    public sealed class SpecRowsAttribute : Attribute
    {
        public string Label { get; }
        public Type AssetType { get; }
        public string[] Columns { get; }

        public SpecRowsAttribute(string label, Type assetType, params string[] columns)
        {
            Label = label;
            AssetType = assetType;
            Columns = columns;
        }
    }

    /// <summary>
    /// Spec のフィールドに付け、どの型（の派生）を選ぶかを Inspector に伝える
    /// </summary>
    [AttributeUsage(AttributeTargets.Field)]
    public sealed class SpecOfAttribute : PropertyAttribute
    {
        public Type BaseType { get; }

        public SpecOfAttribute(Type baseType)
        {
            BaseType = baseType;
        }
    }
}
