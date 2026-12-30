using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using ToriStudio.MemoryRogue.Features.Palette;

namespace ToriStudio.MemoryRogue.Tests.EditMode
{
    /// <summary>
    /// 共通の色のアセットは1つで、使う部品のすべてに渡っていること（渡し忘れると、その画面を開いたときに例外になる）。
    /// </summary>
    public class GamePaletteTests
    {
        private const string PalettePath = "Assets/ScriptableObjects/Visuals/GamePalette.asset";

        [Test]
        public void ThereIsOnePalette()
        {
            var paths = AssetDatabase.FindAssets($"t:{nameof(GamePalette)}").Select(AssetDatabase.GUIDToAssetPath);
            Assert.AreEqual(new[] { PalettePath }, paths.ToArray());
        }

        [Test]
        public void EveryPrefabThatUsesIt_HasIt()
        {
            var palette = AssetDatabase.LoadAssetAtPath<GamePalette>(PalettePath);
            var users = new List<string>();
            var missing = new List<string>();
            foreach (string guid in AssetDatabase.FindAssets("t:Prefab", new[] { "Assets/Prefabs" }))
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
                foreach (var component in prefab.GetComponentsInChildren<MonoBehaviour>(true))
                {
                    if (component == null) continue;
                    var property = new SerializedObject(component).FindProperty("_palette");
                    if (property == null) continue;
                    users.Add(path);
                    if (property.objectReferenceValue != palette)
                    {
                        missing.Add($"{path} {component.GetType().Name}");
                    }
                }
            }
            Assert.IsNotEmpty(users);
            Assert.IsEmpty(missing);
        }

        // 開いているシーンを乱さないよう、シーンは開かずに依存だけを見る
        [Test]
        public void ResultScene_HasIt()
        {
            CollectionAssert.Contains(
                AssetDatabase.GetDependencies("Assets/Scenes/ResultScene.unity", false),
                PalettePath);
        }
    }
}
