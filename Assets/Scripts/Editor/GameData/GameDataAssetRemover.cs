using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;
using ToriStudio.MemoryRogue.Foundation.MasterData;

namespace ToriStudio.MemoryRogue.Editor.GameData
{
    /// <summary>
    /// データ編集ウインドウの「削除」。使っている所を数えて確かめ、カタログから外してゴミ箱へ送る（OS のゴミ箱から戻せる）。
    /// カタログ以外の参照は外さない。消したあとは参照先が空になるので、確認でその数と場所を見せる。
    /// </summary>
    internal static class GameDataAssetRemover
    {
        private const int ListedReferencerCount = 8;

        public static bool ConfirmAndDelete(ScriptableObject asset)
        {
            string path = AssetDatabase.GetAssetPath(asset);
            List<MasterDataCatalog> catalogs = GameDataCatalogHelper.CatalogsFor(asset)
                .Where(catalog => GameDataCatalogHelper.Contains(catalog, asset))
                .ToList();
            List<string> referencers = FindReferencers(path, catalogs.Select(AssetDatabase.GetAssetPath));

            string message = $"{path}\n\nゴミ箱へ送ります。";
            if (catalogs.Count > 0)
            {
                message += $"\n{string.Join(", ", catalogs.Select(catalog => catalog.name))} からも外します。";
            }
            if (referencers.Count > 0)
            {
                message += $"\n\nほかに {referencers.Count} か所で使われていて、そこは空になります:\n"
                    + string.Join("\n", referencers.Take(ListedReferencerCount))
                    + (referencers.Count > ListedReferencerCount ? "\n…" : string.Empty);
            }
            if (!EditorUtility.DisplayDialog($"{asset.name} を削除しますか？", message, "削除する", "やめる")) return false;

            foreach (MasterDataCatalog catalog in catalogs)
            {
                GameDataCatalogHelper.Remove(catalog, asset);
            }
            return AssetDatabase.MoveAssetToTrash(path);
        }

        // Assets の中で、このアセットを直接参照しているもの（カタログは別に外すので除く）
        private static List<string> FindReferencers(string path, IEnumerable<string> excluded)
        {
            var skip = new HashSet<string>(excluded) { path };
            return AssetDatabase.GetAllAssetPaths()
                .Where(candidate => candidate.StartsWith("Assets/") && !skip.Contains(candidate) && !AssetDatabase.IsValidFolder(candidate))
                .Where(candidate => AssetDatabase.GetDependencies(candidate, false).Contains(path))
                .OrderBy(candidate => candidate)
                .ToList();
        }
    }
}
