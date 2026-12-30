using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using Layer = ToriStudio.ScreenSheets.Editor.ScreenSheetSortingLayerPlanner.Layer;

namespace ToriStudio.ScreenSheets.Editor
{
    /// <summary>Tags and Layers（ProjectSettings/TagManager.asset）の SortingLayer を、設定どおりに読み書きする</summary>
    internal static class ScreenSheetSortingLayerSync
    {
        private const string TagManagerPath = "ProjectSettings/TagManager.asset";

        // 設定どおりにするには何が変わるか（書き込まない）
        internal static ScreenSheetSortingLayerPlanner.Changes Inspect(ScreenSheetSettings settings)
        {
            var existing = ReadLayers();
            return ScreenSheetSortingLayerPlanner.Diff(existing, Plan(existing, settings));
        }

        // 設定どおりにして、何が変わったかを返す
        internal static ScreenSheetSortingLayerPlanner.Changes Apply(ScreenSheetSettings settings)
        {
            var existing = ReadLayers();
            var plan = Plan(existing, settings);
            var changes = ScreenSheetSortingLayerPlanner.Diff(existing, plan);
            if (!changes.Any) return changes;

            var taken = new HashSet<uint>(existing.Select(l => l.Id).Concat(plan.Select(l => l.Id)));
            WriteLayers(plan.Select(l => l.Id != 0 || l.Name == ScreenSheetSortingLayerPlanner.DefaultLayerName ? l : new Layer(
                l.Name,
                NewId(taken))).ToList());
            return changes;
        }

        internal static List<Layer> ReadLayers()
        {
            var layers = LoadTagManager().FindProperty("m_SortingLayers");
            var list = new List<Layer>();
            for (int i = 0; i < layers.arraySize; i++)
            {
                var entry = layers.GetArrayElementAtIndex(i);
                list.Add(new Layer(
                    entry.FindPropertyRelative("name").stringValue,
                    entry.FindPropertyRelative("uniqueID").uintValue));
            }
            return list;
        }

        // Tags and Layers にも設定にもない、新しい層の ID
        internal static uint NewTemplateId(IEnumerable<uint> alsoTaken)
        {
            var taken = new HashSet<uint>(ReadLayers().Select(l => l.Id).Concat(alsoTaken));
            return NewId(taken);
        }

        private static List<Layer> Plan(List<Layer> existing, ScreenSheetSettings settings)
        {
            var templates = settings.SheetLayers.Select((id, i) => new Layer(
                settings.SheetLayerNames[i],
                (uint)id)).ToList();
            return ScreenSheetSortingLayerPlanner.Plan(existing, templates, settings.MaxSheetCount);
        }

        private static SerializedObject LoadTagManager() => new SerializedObject(AssetDatabase.LoadAllAssetsAtPath(TagManagerPath)[0]);

        private static void WriteLayers(List<Layer> list)
        {
            var tagManager = LoadTagManager();
            var layers = tagManager.FindProperty("m_SortingLayers");
            layers.arraySize = list.Count;
            for (int i = 0; i < list.Count; i++)
            {
                var entry = layers.GetArrayElementAtIndex(i);
                entry.FindPropertyRelative("name").stringValue = list[i].Name;
                entry.FindPropertyRelative("uniqueID").uintValue = list[i].Id;
                var locked = entry.FindPropertyRelative("locked");
                if (locked != null)
                {
                    locked.boolValue = false;
                }
            }
            tagManager.ApplyModifiedProperties();
            AssetDatabase.SaveAssets();
        }

        // Unity と同じく乱数で作る（0 は Default 用）。SortingLayer.id は int なので int の範囲で
        private static uint NewId(HashSet<uint> taken)
        {
            var random = new System.Random();
            uint id;
            do
            {
                id = (uint)random.Next(1, int.MaxValue);
            }
            while (!taken.Add(id));
            return id;
        }
    }
}
