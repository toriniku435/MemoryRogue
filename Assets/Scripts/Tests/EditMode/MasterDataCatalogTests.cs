using System.Linq;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using ToriStudio.MemoryRogue.Common.MasterData;
using ToriStudio.MemoryRogue.Common.PackageImpl.Tutorials;
using ToriStudio.MemoryRogue.Features.Cards;
using ToriStudio.MemoryRogue.Features.Units;

namespace ToriStudio.MemoryRogue.Tests.EditMode
{
    /// <summary>
    /// セーブとシーン間の受け渡しはカード・敵を ID で持ち、MasterDataManager から引き直す。
    /// 一覧に載せ忘れたものは、再開したとき・戦闘に入ったときに黙って消えてしまうので、全部載っているかを確かめる
    /// </summary>
    public sealed class MasterDataCatalogTests
    {
        [Test]
        public void EveryCardData_IsInTheCatalog()
        {
            AssertEveryAssetIsInTheCatalog<CardData, CardCatalog>("Assets/ScriptableObjects/CardCatalog.asset");
        }

        [Test]
        public void EveryEnemyData_IsInTheCatalog()
        {
            AssertEveryAssetIsInTheCatalog<EnemyData, EnemyCatalog>("Assets/ScriptableObjects/EnemyCatalog.asset");
        }

        [Test]
        public void EveryTutorialSequence_IsInTheCatalog()
        {
            AssertEveryAssetIsInTheCatalog<TutorialSequence, TutorialCatalog>("Assets/ScriptableObjects/TutorialCatalog.asset");
        }

        [Test]
        public void CardIds_AreUnique()
        {
            CollectionAssert.AllItemsAreUnique(
                LoadAll<CardData>().Select(card => card.Id).ToList(),
                "同じ ID のコマンドがある（ID で引き直すときに取り違える）");
        }

        [Test]
        public void EnemyIds_AreUnique()
        {
            CollectionAssert.AllItemsAreUnique(
                LoadAll<EnemyData>().Select(enemy => enemy.Id).ToList(),
                "同じ ID の敵がある（ID で引き直すときに取り違える）");
        }

        private void AssertEveryAssetIsInTheCatalog<TData, TCatalog>(string path)
            where TData : ScriptableObject, IMasterData
            where TCatalog : MasterDataCatalog<TData>
        {
            var catalog = AssetDatabase.LoadAssetAtPath<TCatalog>(path);
            Assert.IsNotNull(catalog, path + " が無い");

            foreach (var data in LoadAll<TData>())
            {
                Assert.AreSame(data, catalog.Find(data.Id), $"{data.Id} が {typeof(TCatalog).Name} に載っていない");
            }
        }

        private TData[] LoadAll<TData>() where TData : Object
        {
            return AssetDatabase.FindAssets("t:" + typeof(TData).Name)
                .Select(guid => AssetDatabase.LoadAssetAtPath<TData>(AssetDatabase.GUIDToAssetPath(guid)))
                .ToArray();
        }
    }
}
