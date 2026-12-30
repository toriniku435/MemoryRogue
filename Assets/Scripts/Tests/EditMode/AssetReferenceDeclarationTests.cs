using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEditor;
using ToriStudio.MemoryRogue.Foundation.AssetLoading;
using ToriStudio.MemoryRogue.Foundation.GameData;

namespace ToriStudio.MemoryRogue.Tests.EditMode
{
    /// <summary>
    /// どのデータアセットも、持っている AssetReference をすべて AddAssetReferences で申告していること。
    /// 申告から漏れた参照は AssetLoader に読まれず、画面ではアセットが無いときの表示（1枚絵など）になるだけで、エラーにならない
    /// </summary>
    public sealed class AssetReferenceDeclarationTests
    {
        [Test]
        public void EveryAssetReference_IsDeclared()
        {
            var missing = new List<string>();
            foreach (var guid in AssetDatabase.FindAssets($"t:{nameof(GameDataAsset)}"))
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                var asset = AssetDatabase.LoadAssetAtPath<GameDataAsset>(path);
                if (asset == null) continue;

                var list = new AssetReferenceList();
                asset.AddAssetReferences(list);
                var declared = new HashSet<object>(list.References);
                int undeclared = AssetReferenceCollector.Collect(asset).Count(reference => !declared.Contains(reference));
                if (undeclared > 0)
                {
                    missing.Add($"{path}（{asset.GetType().Name}）: {undeclared} 個");
                }
            }

            Assert.That(
                missing,
                Is.Empty,
                "AddAssetReferences で申告されていない AssetReference がある:\n" + string.Join("\n", missing));
        }
    }
}
