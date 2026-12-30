using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using ToriStudio.MemoryRogue.Features.Cards;
using ToriStudio.MemoryRogue.Features.Statuses;
using ToriStudio.MemoryRogue.Features.Units;
using ToriStudio.MemoryRogue.Foundation.Specs;

namespace ToriStudio.MemoryRogue.Tests.EditMode
{
    /// <summary>
    /// Spec（ID と値で保存する効果・敵の行動の選び方・初期状態）の宣言と、アセットに保存された中身が今のコードで作れること
    /// </summary>
    public sealed class SpecRegistryTests
    {
        private static readonly Type[] BaseTypes = { typeof(CardEffectBase), typeof(IEnemyCardPicker), typeof(IStatusEffect) };

        private static IEnumerable<(string Path, Type BaseType, Spec Spec)> AssetSpecs()
        {
            foreach (var guid in AssetDatabase.FindAssets("t:CardData"))
            {
                var path = AssetDatabase.GUIDToAssetPath(guid);
                var card = AssetDatabase.LoadAssetAtPath<CardData>(path);
                foreach (var spec in Read<Spec[]>(card, "_effectSpecs") ?? new Spec[0])
                {
                    yield return (path, typeof(CardEffectBase), spec);
                }
            }
            foreach (var guid in AssetDatabase.FindAssets("t:EnemyData"))
            {
                var path = AssetDatabase.GUIDToAssetPath(guid);
                var enemy = AssetDatabase.LoadAssetAtPath<EnemyData>(path);
                yield return (path, typeof(IEnemyCardPicker), Read<Spec>(enemy, "_cardPickerSpec"));
                foreach (var spec in Read<Spec[]>(enemy, "_initialStatusEffects") ?? new Spec[0])
                {
                    yield return (path, typeof(IStatusEffect), spec);
                }
            }
        }

        [Test]
        public void Declarations_HaveNoErrors([ValueSource(nameof(BaseTypes))] Type baseType)
        {
            Assert.IsEmpty(
                SpecRegistry.DefinitionErrors(baseType),
                string.Join("\n", SpecRegistry.DefinitionErrors(baseType)));
        }

        // 効果と行動の選び方は、どれも Inspector で選べること（ID の付け忘れ）
        [TestCase(typeof(CardEffectBase))]
        [TestCase(typeof(IEnemyCardPicker))]
        public void EveryConcreteType_HasASpecId(Type baseType)
        {
            var missing = baseType.Assembly.GetTypes()
                .Where(t => !t.IsAbstract && !t.IsInterface && baseType.IsAssignableFrom(t))
                .Where(t => SpecRegistry.TypesOf(baseType).All(s => s.Type != t))
                .Select(t => t.FullName)
                .ToList();
            Assert.IsEmpty(missing, "[SpecId] が無い:\n" + string.Join("\n", missing));
        }

        [Test]
        public void EveryAssetSpec_IsValid()
        {
            var errors = new List<string>();
            foreach (var (path, baseType, spec) in AssetSpecs())
            {
                if (spec == null || spec.IsEmpty)
                {
                    errors.Add($"{path}: 空の項目があります");
                    continue;
                }
                var error = SpecRegistry.Validate(baseType, spec);
                if (error != null)
                {
                    errors.Add($"{path}: {error}");
                }
            }
            Assert.IsEmpty(errors, string.Join("\n", errors));
        }

        [Test]
        public void Create_PassesTheValuesToTheConstructorInOrder()
        {
            var effect = (IRandomCardEffect)SpecRegistry.Create<CardEffectBase>(new Spec("ChanceAttack", new[] { 100, 9 }));
            var user = new UnitStatusModel(maxHp: 30, maxStamina: 3);
            var target = new UnitStatusModel(maxHp: 30, maxStamina: 3);

            effect.ExecuteWithRandom(user, target, new System.Random(0));

            Assert.AreEqual(21, target.CurrentHp);
        }

        [Test]
        public void Create_BuildsRowsFromTheRemainingAssetsAndValues()
        {
            var attack = ScriptableObject.CreateInstance<CardData>();
            var summon = ScriptableObject.CreateInstance<CardData>();
            var spec = new Spec("HpPhase", new[] { 50, 3, 1, 0 }, new UnityEngine.Object[] { summon, attack });

            var picker = SpecRegistry.Create<IEnemyCardPicker>(spec);
            var picked = picker.Pick(new[] { attack, summon }, 2, 2, new EnemyPickContext(100, 100, 1, 2, 0));

            CollectionAssert.AreEqual(new[] { attack, attack }, picked);
        }

        [Test]
        public void Validate_RejectsAnUnknownIdAndAWrongValueCount()
        {
            Assert.IsNotNull(SpecRegistry.Validate(typeof(CardEffectBase), new Spec("NoSuchEffect")));
            Assert.IsNotNull(SpecRegistry.Validate(typeof(CardEffectBase), new Spec("BasicAttack", new[] { 1, 2 })));
            Assert.IsNull(SpecRegistry.Validate(typeof(CardEffectBase), new Spec("BasicAttack", new[] { 1 })));
        }

        private static T Read<T>(object target, string fieldName)
        {
            var field = target.GetType().GetField(
                fieldName,
                System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);
            return (T)field.GetValue(target);
        }
    }
}
