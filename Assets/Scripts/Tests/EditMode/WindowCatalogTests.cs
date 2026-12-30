using System;
using System.Linq;
using System.Runtime.Serialization;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using ToriStudio.WindowHosting;
using ToriStudio.MemoryRogue.Common.PackageImpl.WindowHosting;

namespace ToriStudio.MemoryRogue.Tests.EditMode
{
    /// <summary>
    /// カタログの抜けや取り違えは、そのウインドウを生成したとき（シーンを開いたとき）まで分からないので、ここで先に確かめる
    /// </summary>
    public sealed class WindowCatalogTests
    {
        private const string CatalogPath = "Assets/ScriptableObjects/WindowCatalog.asset";

        [Test]
        public void EveryWindowId_HasAPrefab()
        {
            var catalog = LoadCatalog();
            foreach (WindowId id in Enum.GetValues(typeof(WindowId)))
            {
                Assert.IsNotNull(catalog.Find(id), $"WindowCatalog に {id} のプレハブがありません");
            }
        }

        [Test]
        public void NoWindowId_IsRegisteredTwice()
        {
            var entries = new SerializedObject(LoadCatalog()).FindProperty("_entries");
            var ids = Enumerable.Range(0, entries.arraySize)
                .Select(i => entries.GetArrayElementAtIndex(i).FindPropertyRelative("Id").enumValueIndex)
                .ToList();
            Assert.AreEqual(ids.Count, ids.Distinct().Count(), "WindowCatalog に同じ WindowId が2つあります（先のものしか使われない）");
        }

        // プレハブの Initializer が受け取る初期化データの Id が、カタログでそのプレハブを引く Id と同じこと。
        // 食い違うと、生成したときに型の違うデータを渡すことになる
        [Test]
        public void EveryPrefab_HasAnInitializerForItsWindowId()
        {
            var catalog = LoadCatalog();
            foreach (WindowId id in Enum.GetValues(typeof(WindowId)))
            {
                var prefab = catalog.Find(id);
                if (prefab == null) continue;

                var initializers = prefab.GetComponentsInChildren<MonoBehaviour>(true).Where(IsWindowInitializer).ToArray();
                Assert.AreEqual(1, initializers.Length, $"{prefab.name}（{id}）には WindowInitializerBase が1つだけ要ります");
                Assert.AreSame(
                    prefab,
                    initializers[0].gameObject,
                    $"{prefab.name}（{id}）の WindowInitializerBase はプレハブのルートに付けます");

                var dataType = InitDataTypeOf(initializers[0].GetType());
                // Id は定数を返すだけなので、コンストラクタの依存を用意せずに読む
                Assert.IsTrue(
                    typeof(ICatalogWindowData).IsAssignableFrom(dataType),
                    $"{dataType.Name} が ICatalogWindowData を実装していません");
                var data = (ICatalogWindowData)FormatterServices.GetUninitializedObject(dataType);
                Assert.AreEqual(
                    id,
                    data.Id,
                    $"{prefab.name} の {initializers[0].GetType().Name} は {dataType.Name}（{data.Id}）を受け取ります");
            }
        }

        // ウインドウの View への参照（SerializeField）が抜けていると、Initialize で Presenter を組み立てたときに落ちる
        [Test]
        public void EveryInitializer_HasItsReferencesAssigned()
        {
            var catalog = LoadCatalog();
            foreach (WindowId id in Enum.GetValues(typeof(WindowId)))
            {
                var prefab = catalog.Find(id);
                var initializer = prefab != null ? prefab.GetComponents<MonoBehaviour>().FirstOrDefault(IsWindowInitializer) : null;
                if (initializer == null) continue;

                var property = new SerializedObject(initializer).GetIterator();
                while (property.NextVisible(true))
                {
                    if (property.propertyType != SerializedPropertyType.ObjectReference || property.name == "m_Script") continue;
                    Assert.IsNotNull(
                        property.objectReferenceValue,
                        $"{prefab.name} の {initializer.GetType().Name}.{property.name} が未設定です");
                }
            }
        }

        private WindowCatalog LoadCatalog()
        {
            var catalog = AssetDatabase.LoadAssetAtPath<WindowCatalog>(CatalogPath);
            Assert.IsNotNull(catalog, $"{CatalogPath} がありません（GameBoot が CatalogWindowPrefabLoader に渡す）");
            return catalog;
        }

        private bool IsWindowInitializer(MonoBehaviour component)
        {
            return component != null && FindInitializerBase(component.GetType()) != null;
        }

        // WindowInitializerBase<TData, TPresenter> の型。パッケージの IWindowInitializer は internal なので、基底をたどって見つける
        private Type FindInitializerBase(Type type)
        {
            for (var t = type; t != null; t = t.BaseType)
            {
                if (t.IsGenericType && t.GetGenericTypeDefinition() == typeof(WindowInitializerBase<,>)) return t;
            }
            return null;
        }

        private Type InitDataTypeOf(Type initializerType)
        {
            var initializerBase = FindInitializerBase(initializerType);
            if (initializerBase != null) return initializerBase.GetGenericArguments()[0];
            throw new InvalidOperationException($"{initializerType.Name} は WindowInitializerBase<TData, TPresenter> を継承していません");
        }
    }
}
