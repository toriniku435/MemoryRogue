using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using ToriStudio.MemoryRogue.Common.Boot;
using ToriStudio.MemoryRogue.Common.PackageImpl.SceneTransition;

namespace ToriStudio.MemoryRogue.Tests.EditMode
{
    /// <summary>
    /// 起動の後はデータを持って最初の画面へ遷移するので、そのシーンのデータ（StandaloneSceneDataBase）が GameBoot に無いと、
    /// エディタでそのシーンを開いて再生しても入れない（エラーが出るだけ）。作るデータの遷移先が食い違っていても入れない
    /// </summary>
    public sealed class InitialSceneDataFactoryTests
    {
        private const string BootPath = "Assets/Prefabs/Boot/GameBoot.prefab";

        [Test]
        public void GameBoot_ListsOneSourcePerScene()
        {
            var sources = BootSources();
            CollectionAssert.AllItemsAreNotNull(sources, "GameBoot の _standaloneScenes に空きがあります");
            CollectionAssert.AllItemsAreUnique(sources.Select(source => source.SceneName), "同じシーンのデータが2つあります");
        }

        [Test]
        public void EveryBuildScene_HasASource()
        {
            var factory = new InitialSceneDataFactory(BootSources());

            foreach (var path in GameBuildScenes.EnteredScenePaths())
            {
                var name = Path.GetFileNameWithoutExtension(path);
                Assert.IsTrue(factory.Sources.ContainsKey(name), $"{name} を単体で再生したときのデータが GameBoot にありません");
            }
        }

        // 遷移先が違うデータを作ると、遷移はエラーにしてそのシーンに入らない
        [Test]
        public void EverySource_CreatesDataForItsOwnScene()
        {
            foreach (var source in BootSources())
            {
                var data = source.Create();
                Assert.IsNotNull(data, source.name);
                Assert.AreEqual(source.SceneName, data.Destination, $"{source.name} が作るデータの遷移先");
            }
        }

        // リリースでは仮データを使わないので、リリースで起動の後に入るシーン（BootTarget の既定、タイトル）だけは本番用であること
        [Test]
        public void ReleaseFirstScene_IsUsedInRelease()
        {
            var first = BootTarget.SceneName;
            var source = BootSources().FirstOrDefault(s => s.SceneName == first);
            Assert.IsNotNull(source, first);
            Assert.IsTrue(source.UsedInRelease, $"{source.name} はリリースでも使うので UsedInRelease を true にしてください");
        }

        private StandaloneSceneDataBase[] BootSources()
        {
            var boot = new SerializedObject(AssetDatabase.LoadAssetAtPath<GameObject>(BootPath).GetComponent<GameBoot>());
            var array = boot.FindProperty("_standaloneScenes");
            return Enumerable.Range(0, array.arraySize)
                .Select(i => array.GetArrayElementAtIndex(i).objectReferenceValue as StandaloneSceneDataBase)
                .ToArray();
        }
    }
}
