using System;

namespace ToriStudio.MemoryRogue.Foundation.GameData
{
    /// <summary>
    /// Game Data ウインドウのカテゴリ。付けた型と、その派生のアセットがそのカテゴリに並ぶ。
    /// 同じ名前を複数の型に付けると1つのカテゴリにまとまる（並び順は小さいほう）。
    /// </summary>
    [AttributeUsage(AttributeTargets.Class, Inherited = false)]
    public sealed class DataCategoryAttribute : Attribute
    {
        public string Label { get; }

        public int Order { get; }

        public DataCategoryAttribute(string label, int order)
        {
            Label = label;
            Order = order;
        }
    }
}
