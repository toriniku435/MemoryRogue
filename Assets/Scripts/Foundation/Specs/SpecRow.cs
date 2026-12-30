using System.Collections.Generic;
using Object = UnityEngine.Object;

namespace ToriStudio.MemoryRogue.Foundation.Specs
{
    /// <summary>
    /// SpecRows で受け取る1行（アセット1つと int の並び）
    /// </summary>
    public readonly struct SpecRow
    {
        public Object Asset { get; }
        public IReadOnlyList<int> Values { get; }

        public SpecRow(Object asset, IReadOnlyList<int> values)
        {
            Asset = asset;
            Values = values;
        }
    }
}
