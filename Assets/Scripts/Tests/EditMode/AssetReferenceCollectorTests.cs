using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.AddressableAssets;
using ToriStudio.MemoryRogue.Features.Units;

namespace ToriStudio.MemoryRogue.Tests.EditMode
{
    /// <summary>
    /// AssetReferenceCollector のテスト。
    /// </summary>
    public sealed class AssetReferenceCollectorTests
    {
        private const string GuidA = "00000000000000000000000000000001";
        private const string GuidB = "00000000000000000000000000000002";
        private const string GuidC = "00000000000000000000000000000003";
        private const string GuidD = "00000000000000000000000000000004";

        /// <summary>
        /// 集める対象を入れ子で持つ行（テスト用）。
        /// </summary>
        [Serializable]
        private sealed class Row
        {
            public AssetReference reference;
            public int value;
        }

        /// <summary>
        /// 参照を直接・入れ子で持つアセット（テスト用）。
        /// </summary>
        private sealed class Holder
        {
            [SerializeField] private AssetReferenceT<UnitVisualDefinition> _single = new AssetReferenceT<UnitVisualDefinition>(GuidA);
            public AssetReference[] array = { new AssetReference(GuidB) };
            [SerializeField] private List<Row> _rows = new List<Row> { new Row { reference = new AssetReference(GuidC) } };
            // 直列化されないものは読まない
            [NonSerialized] public AssetReference ignored = new AssetReference(GuidD);
            private AssetReference _privateWithoutAttribute = new AssetReference(GuidD);
        }

        [Test]
        public void Collect_FindsFieldsArraysListsAndNestedSerializableClasses()
        {
            var guids = AssetReferenceCollector.Collect(new Holder()).Select(reference => reference.AssetGUID).ToList();

            Assert.That(guids, Is.EquivalentTo(new[] { GuidA, GuidB, GuidC }));
        }

        [Test]
        public void Collect_FindsTheVisualOfEnemyData()
        {
            var enemy = ScriptableObject.CreateInstance<EnemyData>();
            try
            {
                typeof(EnemyData).GetField(
                    "_visual",
                    System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
                    .SetValue(enemy, new AssetReferenceT<UnitVisualDefinition>(GuidA));

                var guids = AssetReferenceCollector.Collect(enemy).Select(reference => reference.AssetGUID).ToList();

                Assert.That(guids, Is.EqualTo(new[] { GuidA }));
            }
            finally
            {
                UnityEngine.Object.DestroyImmediate(enemy);
            }
        }

        [Test]
        public void Collect_IgnoresNull()
        {
            Assert.That(AssetReferenceCollector.Collect(null), Is.Empty);
        }
    }
}
