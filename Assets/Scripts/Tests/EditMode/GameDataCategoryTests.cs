using System;
using System.Linq;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;
using ToriStudio.MemoryRogue.Features.Cards;
using ToriStudio.MemoryRogue.Features.Units;
using ToriStudio.MemoryRogue.Foundation.GameData;
using ToriStudio.MemoryRogue.Foundation.MasterData;

namespace ToriStudio.MemoryRogue.Tests.EditMode
{
    /// <summary>
    /// ゲームの ScriptableObject はすべて GameDataAsset を継ぎ、データ編集ウインドウのどこかのカテゴリに出る。
    /// 基底を継ぎ忘れたり DataCategory を付け忘れたりすると、ウインドウに黙って出ないので、ここで見つける。
    /// </summary>
    public sealed class GameDataCategoryTests
    {
        private static readonly Assembly RuntimeAssembly = typeof(GameDataAsset).Assembly;

        [Test]
        public void EveryScriptableObject_DerivesFromGameDataAsset()
        {
            Type[] missing = RuntimeAssembly.GetTypes()
                .Where(type => typeof(ScriptableObject).IsAssignableFrom(type) && !typeof(GameDataAsset).IsAssignableFrom(type))
                .ToArray();

            Assert.IsEmpty(
                missing,
                "GameDataAsset を継いでいない: " + string.Join(", ", missing.Select(type => type.FullName)));
        }

        [Test]
        public void EveryConcreteGameDataAsset_HasACategory()
        {
            Type[] missing = RuntimeAssembly.GetTypes()
                .Where(type => typeof(GameDataAsset).IsAssignableFrom(type) && !type.IsAbstract && !HasCategory(type))
                .ToArray();

            Assert.IsEmpty(
                missing,
                "DataCategory が自分にも基底にもない: " + string.Join(", ", missing.Select(type => type.FullName)));
        }

        // データ編集ウインドウはカタログへの追加と ID の設定をフィールド名で行う（GameDataCatalogHelper / GameDataAssetFactory）
        [Test]
        public void SerializedNamesUsedByTheWindow_Exist()
        {
            const BindingFlags flags = BindingFlags.NonPublic | BindingFlags.Instance;
            Assert.IsNotNull(
                typeof(MasterDataCatalog<CardData>).GetField("_items", flags),
                "MasterDataCatalog<T>._items");
            Assert.IsNotNull(typeof(CardData).GetField("_id", flags), "CardData._id");
            Assert.IsNotNull(typeof(EnemyData).GetField("_id", flags), "EnemyData._id");
        }

        private bool HasCategory(Type type)
        {
            for (Type current = type; current != null && current != typeof(GameDataAsset); current = current.BaseType)
            {
                if (current.IsDefined(typeof(DataCategoryAttribute), false)) return true;
            }
            return false;
        }
    }
}
