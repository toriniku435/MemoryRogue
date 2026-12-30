using System.IO;
using System.Linq;
using System.Reflection;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using ToriStudio.ScreenSheets;
using ToriStudio.MemoryRogue.Common.Boot;
using ToriStudio.MemoryRogue.Common.MasterData;
using ToriStudio.MemoryRogue.Common.PackageImpl.SceneTransition;
using ToriStudio.MemoryRogue.Features.Cards;
using ToriStudio.MemoryRogue.Features.Units;

namespace ToriStudio.MemoryRogue.Tests.EditMode
{
    /// <summary>
    /// 起動の経路は、BootScene が出す GameBoot.prefab（根のスコープとそのエントリポイント）の1か所だけ。崩れてもエラーにならず、何かが常駐しない・二重に起動するだけなので、ここで縛る
    /// </summary>
    public sealed class GameBootTests
    {
        private const string PrefabPath = "Assets/Prefabs/Boot/GameBoot.prefab";
        private const string BootSettingsKey = "ToriStudio.Framework2D.VContainer.BootSettings";

        [Test]
        public void Prefab_AssignsEveryPart()
        {
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(PrefabPath);
            Assert.IsNotNull(prefab, PrefabPath);
            Assert.IsNotNull(prefab.GetComponent<GameLifetimeScope>(), "GameBoot.prefab の根に GameLifetimeScope がありません");
            var boot = new SerializedObject(prefab.GetComponent<GameBoot>());
            foreach (var field in new[] { "_screenSheetFacade", "_soundBackend", "_sceneTransitionEffect", "_messageToast", "_tutorialOverlay", "_windowDissolveBurst", "_windowCatalog", "_playerData" })
            {
                Assert.IsNotNull(boot.FindProperty(field).objectReferenceValue, $"GameBoot の {field} が未設定です");
            }

            // マスターデータの一覧は、型ごとに1つずつ（無い型は引けない）
            var catalogs = boot.FindProperty("_masterDataCatalogs");
            var catalogTypes = new System.Collections.Generic.List<System.Type>();
            for (int i = 0; i < catalogs.arraySize; i++)
            {
                var catalog = catalogs.GetArrayElementAtIndex(i).objectReferenceValue as MasterDataCatalog;
                Assert.IsNotNull(catalog, $"GameBoot の _masterDataCatalogs[{i}] が未設定です");
                catalogTypes.Add(catalog.DataType);
            }
            CollectionAssert.AllItemsAreUnique(catalogTypes, "同じ型のマスターデータの一覧が2つあります");
            CollectionAssert.IsSubsetOf(new[] { typeof(CardData), typeof(EnemyData) }, catalogTypes, "コマンドか敵のマスターデータの一覧がありません");

            var soundBackend = (Component)boot.FindProperty("_soundBackend").objectReferenceValue;
            Assert.IsNotNull(
                new SerializedObject(soundBackend).FindProperty("_library").objectReferenceValue,
                "AudioSourceSoundBackend の Sound Library が未設定です");
        }

        // シートに入らない Canvas はカメラに繋がれず Overlay 扱いになり、SortingLayer が効かない（エラーは出ない）。
        // 部品の Canvas はすべていずれかのシートの配下にあり、そのシートはすべてシステムのシートの配列に入っていること
        [Test]
        public void SystemSheets_CoverEveryPartsCanvas()
        {
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(PrefabPath);
            foreach (var canvas in prefab.GetComponentsInChildren<Canvas>(true))
            {
                Assert.IsNotNull(
                    canvas.GetComponentInParent<ScreenSheet>(true),
                    $"{canvas.name}: 親に ScreenSheet がありません");
            }

            var manager = prefab.GetComponentInChildren<ScreenSheetFacade>(true);
            Assert.IsNotNull(manager, "GameBoot に ScreenSheetFacade がありません");
            var property = new SerializedObject(manager).FindProperty("_systemSheets");
            var listed = Enumerable.Range(
                0,
                property.arraySize).Select(i => property.GetArrayElementAtIndex(i).objectReferenceValue).ToArray();
            CollectionAssert.AllItemsAreNotNull(listed, "_systemSheets に空きがあります");
            CollectionAssert.AreEquivalent(
                prefab.GetComponentsInChildren<ScreenSheet>(true),
                listed,
                "ScreenSheetFacade の _systemSheets が、部品の ScreenSheet と一致しません");
        }

        // 起動するのは BootScene の根のスコープ（GameBootEntryPoint）だけ。シーンの読み込みに合わせて自分で起動するものは無い
        // （SubsystemRegistration はドメインリロード対策の static の片付けなので除く）
        [Test]
        public void NothingRunsOnLoad()
        {
            const BindingFlags flags = BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic;
            var runners = typeof(GameBoot).Assembly.GetTypes()
                .SelectMany(type => type.GetMethods(flags))
                .Where(method => method.GetCustomAttribute<RuntimeInitializeOnLoadMethodAttribute>() is { } attribute
                                 && attribute.loadType != RuntimeInitializeLoadType.SubsystemRegistration)
                .Select(method => $"{method.DeclaringType.Name}.{method.Name}")
                .ToArray();
            CollectionAssert.IsEmpty(runners);
        }

        // ビルドで最初に開くのは BootScene で、そこで出すプレハブ（BootSettings）は GameBoot.prefab。設定がビルドに入らないと起動しない
        [Test]
        public void BootScene_IsFirstBuildScene_AndCreatesGameBoot()
        {
            var first = EditorBuildSettings.scenes.First(s => s.enabled).path;
            Assert.AreEqual(
                SceneName.Boot,
                Path.GetFileNameWithoutExtension(first),
                "Build Settings の先頭が BootScene ではありません");

            EditorBuildSettings.TryGetConfigObject(BootSettingsKey, out ScriptableObject settings);
            Assert.IsNotNull(settings, "BootSettings が登録されていません");
            CollectionAssert.Contains(PlayerSettings.GetPreloadedAssets(), settings, "BootSettings が Preloaded Assets にありません");
            var root = new SerializedObject(settings).FindProperty("_rootScope").objectReferenceValue;
            Assert.AreEqual(PrefabPath, AssetDatabase.GetAssetPath(root), "BootSettings の Root Scope");
        }
    }
}
