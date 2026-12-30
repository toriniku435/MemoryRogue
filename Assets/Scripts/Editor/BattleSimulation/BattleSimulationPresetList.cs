using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace ToriStudio.MemoryRogue.Editor.BattleSimulation
{
    /// <summary>
    /// 残してある条件の一覧。同じ名前は1つだけで、名前順に並ぶ。ファイルへの読み書きは BattleSimulationPresetStore が持つ。
    /// </summary>
    [Serializable]
    public sealed class BattleSimulationPresetList
    {
        [SerializeField] private List<BattleSimulationPreset> _items = new();

        public IReadOnlyList<BattleSimulationPreset> Items => _items;

        // 無ければ null
        public BattleSimulationPreset Find(string name) => _items.FirstOrDefault(item => item.Name == name);

        // 無ければ null
        public BattleSimulationPreset FindSameCondition(BattleSimulationPreset condition)
        {
            return _items.FirstOrDefault(item => item.HasSameCondition(condition));
        }

        // 同じ名前があれば置き換える
        public void Put(BattleSimulationPreset preset)
        {
            Remove(preset.Name);
            _items.Add(preset);
            _items.Sort((a, b) => string.CompareOrdinal(a.Name, b.Name));
        }

        public void Remove(string name)
        {
            _items.RemoveAll(item => item.Name == name);
        }
    }
}
