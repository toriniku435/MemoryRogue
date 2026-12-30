using UnityEditor;
using UnityEngine;

namespace ToriStudio.MemoryRogue.Editor.BattleSimulation
{
    /// <summary>
    /// 残してある条件を ProjectSettings の1ファイルに読み書きする（git で共有でき、製品には入らない）。
    /// </summary>
    [FilePath("ProjectSettings/BattleSimulatorPresets.asset", FilePathAttribute.Location.ProjectFolder)]
    internal sealed class BattleSimulationPresetStore : ScriptableSingleton<BattleSimulationPresetStore>
    {
        [SerializeField] private BattleSimulationPresetList _presets = new();

        public BattleSimulationPresetList Presets => _presets;

        public void Put(BattleSimulationPreset preset)
        {
            _presets.Put(preset);
            Save(saveAsText: true);
        }

        public void Remove(string name)
        {
            _presets.Remove(name);
            Save(saveAsText: true);
        }
    }
}
