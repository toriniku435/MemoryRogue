using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.AddressableAssets;
using ToriStudio.MemoryRogue.Features.Units;

namespace ToriStudio.MemoryRogue.Tests.EditMode
{
    /// <summary>
    /// Addressables に入れたアセット（とそれが参照するもの）を、ビルトインのデータ（ビルドに入るシーン・事前読み込みのアセットと、その参照の先）が持っていないこと。
    /// 両方から届くアセットはビルドの中身とバンドルに1つずつ入り、実行時に別のインスタンスになる。Localization のグループはパッケージが管理するので見ない
    /// </summary>
    public sealed class AddressablesDuplicateTests
    {
        // スクリプトはバンドルに入らないので、両方から参照されても重複しない
        private static readonly string[] IgnoredExtensions = { ".cs", ".dll", ".asmdef" };

        [Test]
        public void AddressableAssets_AreNotReachedFromBuiltInData()
        {
            var settings = AddressableAssetSettingsDefaultObject.Settings;
            Assert.That(settings, Is.Not.Null, "Addressables の設定が見つからない");

            var builtIn = new HashSet<string>(AssetDatabase.GetDependencies(BuiltInRoots().ToArray(), true));
            var duplicates = new List<string>();
            foreach (var group in settings.groups.Where(group => group != null && !group.Name.StartsWith("Localization")))
            {
                foreach (var entry in group.entries)
                {
                    foreach (var dependency in AssetDatabase.GetDependencies(entry.AssetPath, true))
                    {
                        if (IgnoredExtensions.Contains(Path.GetExtension(dependency))) continue;
                        if (builtIn.Contains(dependency))
                        {
                            duplicates.Add($"{group.Name}/{entry.address}: {dependency}");
                        }
                    }
                }
            }

            Assert.That(duplicates, Is.Empty, "ビルトインのデータからも参照されている（両方に入る）:\n" + string.Join("\n", duplicates));
        }

        [Test]
        public void EveryUnitVisualDefinition_IsAddressable()
        {
            var settings = AddressableAssetSettingsDefaultObject.Settings;
            var missing = AssetDatabase.FindAssets($"t:{nameof(UnitVisualDefinition)}")
                .Where(guid => settings.FindAssetEntry(guid) == null)
                .Select(AssetDatabase.GUIDToAssetPath)
                .ToList();

            Assert.That(
                missing,
                Is.Empty,
                "Addressables に入っていない（AssetReference から読めない）:\n" + string.Join("\n", missing));
        }

        private IEnumerable<string> BuiltInRoots()
        {
            foreach (var scene in EditorBuildSettings.scenes.Where(scene => scene.enabled))
            {
                yield return scene.path;
            }
            foreach (var asset in PlayerSettings.GetPreloadedAssets().Where(asset => asset != null))
            {
                yield return AssetDatabase.GetAssetPath(asset);
            }
        }
    }
}
