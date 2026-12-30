using System.Collections.Generic;
using System.Linq;

namespace ToriStudio.ScreenSheets.Editor
{
    /// <summary>
    /// SortingLayer の並びを設定から決める純粋な計算。Default → テンプレート → ランタイムレイヤーだけを並べ、ほかは消す（範囲外の層は描かれないため）。
    /// アセットは ID で参照するので、ID は残せるものは残す（改名した層からも引き継ぐ。Id 0 は新しく作る）。
    /// </summary>
    public static class ScreenSheetSortingLayerPlanner
    {
        public const string DefaultLayerName = "Default";

        /// <summary>
        /// Sorting Layer 1つ（ID と名前）。
        /// </summary>
        public readonly struct Layer
        {
            public readonly string Name;
            public readonly uint Id;

            public Layer(string name, uint id)
            {
                Name = name;
                Id = id;
            }

            public override string ToString() => $"{Name}({Id})";
        }

        /// <summary>
        /// 今の並びから設定どおりの並びにするための変更（作る・消す・並べ替える）。
        /// </summary>
        public readonly struct Changes
        {
            public readonly List<string> Added;
            public readonly List<string> Removed;
            public readonly List<string> Renamed;
            public readonly bool Reordered;

            public bool Any => Added.Count > 0 || Removed.Count > 0 || Renamed.Count > 0 || Reordered;

            public Changes(List<string> added, List<string> removed, List<string> renamed, bool reordered)
            {
                Added = added;
                Removed = removed;
                Renamed = renamed;
                Reordered = reordered;
            }
        }

        // 設定どおりの並び。templates は層（ID は 0 でない）、existing は今の Tags and Layers
        public static List<Layer> Plan(IReadOnlyList<Layer> existing, IReadOnlyList<Layer> templates, int sheetCount)
        {
            var nameById = new Dictionary<uint, string>();
            var idByName = new Dictionary<string, uint>();
            foreach (var layer in existing)
            {
                nameById[layer.Id] = layer.Name;
                idByName[layer.Name] = layer.Id;
            }

            var used = new HashSet<uint> { 0 };
            var plan = new List<Layer> { new Layer(DefaultLayerName, 0) };
            foreach (var template in templates)
            {
                plan.Add(template);
                used.Add(template.Id);
            }

            for (int sheet = 0; sheet < sheetCount; sheet++)
            {
                foreach (var template in templates)
                {
                    string name = SortingLayerNameHelper.RuntimeName(template.Name, sheet);
                    uint id = 0;
                    if (nameById.TryGetValue(template.Id, out string oldName))
                    {
                        id = Reuse(idByName, used, SortingLayerNameHelper.RuntimeName(oldName, sheet));
                    }
                    if (id == 0)
                    {
                        id = Reuse(idByName, used, name);
                    }
                    plan.Add(new Layer(name, id));
                }
            }
            return plan;
        }

        // existing から plan にするときに何が変わるか
        public static Changes Diff(IReadOnlyList<Layer> existing, IReadOnlyList<Layer> plan)
        {
            var planIds = new HashSet<uint>(plan.Where(l => l.Id != 0 || l.Name == DefaultLayerName).Select(l => l.Id));
            var existingById = existing.ToDictionary(l => l.Id, l => l.Name);

            var added = plan.Where(l => (l.Id == 0 && l.Name != DefaultLayerName) || (l.Id != 0 && !existingById.ContainsKey(l.Id))).Select(l => l.Name).ToList();
            var removed = existing.Where(l => !planIds.Contains(l.Id)).Select(l => l.Name).ToList();
            var renamed = plan.Where(l => l.Id != 0 && existingById.TryGetValue(l.Id, out string old) && old != l.Name)
                .Select(l => $"{existingById[l.Id]} → {l.Name}").ToList();

            var kept = new HashSet<uint>(existing.Select(l => l.Id));
            kept.IntersectWith(planIds);
            bool reordered = !existing.Where(l => kept.Contains(l.Id)).Select(l => l.Id)
                .SequenceEqual(plan.Where(l => kept.Contains(l.Id) && (l.Id != 0 || l.Name == DefaultLayerName)).Select(l => l.Id));
            return new Changes(added, removed, renamed, reordered);
        }

        private static uint Reuse(Dictionary<string, uint> idByName, HashSet<uint> used, string name)
        {
            if (!idByName.TryGetValue(name, out uint id) || id == 0 || used.Contains(id)) return 0;
            used.Add(id);
            return id;
        }
    }
}
