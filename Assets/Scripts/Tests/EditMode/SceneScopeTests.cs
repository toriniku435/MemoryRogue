using System;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text.RegularExpressions;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using ToriStudio.Framework2D.VContainer;
using ToriStudio.MemoryRogue.Common.PackageImpl.SceneTransition;

namespace ToriStudio.MemoryRogue.Tests.EditMode
{
    /// <summary>
    /// どれも壊れてもエラーにならず、遷移で渡したデータが黙って無視されるか、シーンが組み立てられないだけなので、型と配置で確かめる。
    /// シーンは EditMode で開くと作業中のシーンを巻き込むので、YAML のテキストで見る
    /// </summary>
    public sealed class SceneScopeTests
    {
        [Test]
        public void EverySceneScope_DerivesFromSceneLifetimeScope()
        {
            var scopes = typeof(GameSceneLifetimeScope<,,>).Assembly.GetTypes()
                .Where(type => typeof(MonoBehaviour).IsAssignableFrom(type) && type.Name.EndsWith("SceneLifetimeScope") && !type.IsAbstract)
                .ToArray();
            Assert.IsNotEmpty(scopes);
            foreach (var type in scopes)
            {
                Assert.IsTrue(
                    DerivesFrom(type, typeof(SceneLifetimeScope<,,>)),
                    $"{type.Name} が SceneLifetimeScope<TData, TEntry, TViewHolder> を継承していません");
            }
        }

        // LifetimeScopeSceneEnterHook はシーンのスコープに入る。無ければシーンは組み立てられず、2つあればどちらに入るか決まらない
        [Test]
        public void EveryBuildScene_HasExactlyOneScope()
        {
            var scopeGuids = TypeCache.GetTypesDerivedFrom<SceneLifetimeScopeBase>()
                .Where(type => !type.IsAbstract)
                .Select(ScriptGuid)
                .Where(guid => guid != null)
                .ToArray();
            Assert.IsNotEmpty(scopeGuids);

            foreach (var path in GameBuildScenes.EnteredScenePaths())
            {
                var text = File.ReadAllText(path);
                int count = scopeGuids.Sum(guid => Regex.Matches(
                    text,
                    $@"m_Script: {{fileID: 11500000, guid: {guid}").Count);
                Assert.AreEqual(1, count, $"{path} のスコープ（SceneLifetimeScope）の数");
            }
        }

        // ViewHolder はスコープのフィールドで、つなぎ忘れても Presenter が null を踏むまで分からない
        [Test]
        public void EveryBuildScene_ScopeHasEveryViewHolderReference()
        {
            var scopes = TypeCache.GetTypesDerivedFrom<SceneLifetimeScopeBase>()
                .Where(type => !type.IsAbstract)
                .Select(type => (Guid: ScriptGuid(type), Holder: ViewHolderTypeOf(type)))
                .Where(scope => scope.Guid != null && scope.Holder != null)
                .ToArray();
            Assert.IsNotEmpty(scopes);

            foreach (var path in GameBuildScenes.EnteredScenePaths())
            {
                var documents = Regex.Split(ReadYaml(path), @"(?=^--- !u!)", RegexOptions.Multiline);
                foreach (var (guid, holder) in scopes)
                {
                    var scope = documents.FirstOrDefault(d => d.Contains($"m_Script: {{fileID: 11500000, guid: {guid},"));
                    if (scope == null) continue;

                    var block = Regex.Match(scope, @"^  _viewHolder:\n((?:    .*\n)*)", RegexOptions.Multiline);
                    Assert.IsTrue(block.Success, $"{path}: スコープに ViewHolder がありません");
                    AssertReferencesSet(block.Groups[1].Value, holder, "    ", $"{path}: {holder.Name}");
                }
            }
        }

        // Inspector で隠している欄（LifetimeScopeEditor）。親はコードで決め、組み立ては Awake、注入は ComponentInjectionRoot が行う
        [Test]
        public void EveryScope_KeepsLifetimeScopeDefaults()
        {
            var paths = GameBuildScenes.EnteredScenePaths().Append("Assets/Prefabs/Boot/GameBoot.prefab");
            foreach (var path in paths)
            {
                var scopes = Regex.Split(ReadYaml(path), @"(?=^--- !u!)", RegexOptions.Multiline)
                    .Where(d => d.Contains("\n  autoInjectGameObjects:"))
                    .ToArray();
                Assert.IsNotEmpty(scopes, $"{path} にスコープがありません");
                foreach (var scope in scopes)
                {
                    StringAssert.IsMatch(@"\n  parentReference:\n    TypeName: *\n", scope, $"{path}: スコープの親が指定されています");
                    StringAssert.Contains("\n  autoRun: 1\n", scope, $"{path}: スコープの autoRun が切られています");
                    StringAssert.Contains(
                        "\n  autoInjectGameObjects: []",
                        scope,
                        $"{path}: スコープの autoInjectGameObjects が空ではありません");
                }
            }
        }

        private bool DerivesFrom(Type type, Type genericBase)
        {
            for (var current = type.BaseType; current != null; current = current.BaseType)
            {
                if (current.IsGenericType && current.GetGenericTypeDefinition() == genericBase) return true;
            }
            return false;
        }

        // 取り出したときの改行（core.autocrlf）に左右されないよう、LF にそろえて読む
        private string ReadYaml(string path)
        {
            return File.ReadAllText(path).Replace("\r\n", "\n");
        }

        private Type ViewHolderTypeOf(Type scope)
        {
            for (var current = scope.BaseType; current != null; current = current.BaseType)
            {
                if (current.IsGenericType && current.GetGenericTypeDefinition() == typeof(SceneLifetimeScope<,,>)) return current.GetGenericArguments()[2];
            }
            return null;
        }

        // ViewHolder はサブ機能ごとのまとまり（[Serializable] のクラス）を入れ子で持つので、その中まで下りて確かめる
        private void AssertReferencesSet(string block, Type type, string indent, string label)
        {
            foreach (var field in SerializedFields(type))
            {
                var name = $"{label}.{field.Name}";
                if (IsNestedGroup(field.FieldType))
                {
                    var nested = Regex.Match(
                        block,
                        $@"^{indent}{field.Name}:\n((?:{indent}  .*\n)*)",
                        RegexOptions.Multiline);
                    Assert.IsTrue(nested.Success, $"{name} が保存されていません");
                    AssertReferencesSet(nested.Groups[1].Value, field.FieldType, indent + "  ", name);
                    continue;
                }
                var entry = Regex.Match(
                    block,
                    $@"^{indent}{field.Name}:(.*)\n((?:{indent}- .*\n)*)",
                    RegexOptions.Multiline);
                Assert.IsTrue(entry.Success, $"{name} が保存されていません");
                var value = entry.Groups[1].Value + entry.Groups[2].Value;
                StringAssert.Contains("fileID:", value, $"{name} が空です");
                StringAssert.DoesNotContain("{fileID: 0}", value, $"{name} がつながっていません");
            }
        }

        private bool IsNestedGroup(Type type)
        {
            return type.IsClass && !type.IsArray && !typeof(UnityEngine.Object).IsAssignableFrom(type)
                && type.IsDefined(typeof(SerializableAttribute), false);
        }

        private FieldInfo[] SerializedFields(Type type)
        {
            return type.GetFields(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
                .Where(field => field.IsPublic || field.IsDefined(typeof(SerializeField), false))
                .ToArray();
        }

        // テストの中で定義した型など、スクリプトのファイルが無い型は null
        private string ScriptGuid(Type type)
        {
            var path = AssetDatabase.FindAssets($"t:MonoScript {type.Name}")
                .Select(AssetDatabase.GUIDToAssetPath)
                .FirstOrDefault(p => Path.GetFileNameWithoutExtension(p) == type.Name);
            return path == null ? null : AssetDatabase.AssetPathToGUID(path);
        }
    }
}
