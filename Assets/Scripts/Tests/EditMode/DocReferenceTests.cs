using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text.RegularExpressions;
using NUnit.Framework;
using UnityEngine;

namespace ToriStudio.MemoryRogue.Tests.EditMode
{
    /// <summary>
    /// 資料（CLAUDE.md、README、docs）に書いた名前・パス・リンクが、いまも実在することを見張る（名前を変えたときの直し忘れを拾う）。
    /// 文の意味や数値が古くなったことまでは見つけられない。
    /// </summary>
    public sealed class DocReferenceTests
    {
        private const BindingFlags AllMembers =
            BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static | BindingFlags.FlattenHierarchy;

        // 説明のための架空の名前と、コードからは引けない外の名前。昔の名前はここに足さず、資料のほうを直す
        private static readonly HashSet<string> AllowedNames = new HashSet<string>
        {
            // 説明のための例
            "NewType", "_canDrag", "_camelCase", "TakeRegenerationHeal", "Episode1_StageNN_Clear",
            // CardPackData などの頭の語
            "CardPack",
            // unity コマンドの引数、シェーダーのライブラリ
            "testName", "_BlitTexture_TexelSize",
            // ScreenSheet の設定を登録するときのキー
            "ToriStudio.ScreenSheets.Settings",
            // 手元だけにあるフォルダ
            "ArtSource", "SoundSource", "ClassDiagram", "CelerisLab",
        };

        // 手元だけにあるもの（git に入れない）とプロジェクトの外。無い環境でも通るように調べない
        private static readonly string[] LocalOnlyPaths =
        {
            "Assets/@Temp", "ProjectSettings/BattleSimulatorPresets.asset", "Packages/com.unity.",
        };

        // プレハブの中の GameObject のパス。フォルダと同じ名前で始まるので見分けられない
        private static readonly HashSet<string> ObjectPaths = new HashSet<string>
        {
            "Window/Credit/Icon", "Window/Rays",
        };

        private static string ProjectRoot => Path.GetDirectoryName(Path.GetFullPath(Application.dataPath)).Replace('\\', '/');

        [Test]
        public void Names_Exist()
        {
            var words = new Lazy<HashSet<string>>(ReadProjectWords);
            var missing = Docs()
                .SelectMany(doc => doc.Finder.Names().Select(name => (doc.Path, name.Line, name.Name)))
                .Where(name => !AllowedNames.Contains(name.Name) && !IsKnown(words.Value, name.Name))
                .ToList();
            var external = FindLoadedNames(missing.Select(name => name.Name));
            AssertNone(
                missing.Where(name => !external.Contains(name.Name)).Select(name => $"{name.Path}:{name.Line} {name.Name}"),
                "資料に、もう無い名前が書かれています");
        }

        [Test]
        public void TypeMembers_Exist()
        {
            var types = ProjectTypes().ToLookup(SimpleName);
            var missing = Docs()
                .SelectMany(doc => doc.Finder.TypeMembers().Select(member => (doc.Path, member.Line, member.Type, member.Member)))
                .Where(member => types.Contains(member.Type) && !types[member.Type].Any(type => HasMember(type, member.Member)));
            AssertNone(
                missing.Select(member => $"{member.Path}:{member.Line} {member.Type}.{member.Member}"),
                "資料に、その型にはもう無いメンバーが書かれています");
        }

        [Test]
        public void Namespaces_Exist()
        {
            var known = new HashSet<string>(Directory.GetFiles(ProjectRoot + "/Assets/Scripts", "*.asmdef", SearchOption.AllDirectories)
                .Concat(Directory.GetFiles(ProjectRoot + "/Packages", "*.asmdef", SearchOption.AllDirectories))
                .SelectMany(path => Prefixes(Path.GetFileNameWithoutExtension(path))));
            foreach (var type in ProjectTypes())
            {
                known.UnionWith(Prefixes(type.Namespace + "." + SimpleName(type)));
            }
            var missing = Docs()
                .SelectMany(doc => doc.Finder.Namespaces().Select(name => (doc.Path, name.Line, name.Name)))
                .Where(name => !AllowedNames.Contains(name.Name))
                .Where(name => !known.Contains(name.Name) && !known.Contains(Path.ChangeExtension(name.Name, null)));
            AssertNone(
                missing.Select(name => $"{name.Path}:{name.Line} {name.Name}"),
                "資料に、もう無い名前空間が書かれています");
        }

        [Test]
        public void Paths_Exist()
        {
            var paths = ReadProjectPaths();
            var folders = new HashSet<string>(paths.Where(path => path.IsFolder).Select(path => Path.GetFileName(path.Path)));
            var suffixes = new HashSet<string>(paths.SelectMany(path => Suffixes(path.Path)));
            var missing = Docs()
                .SelectMany(doc => doc.Finder.Paths().Select(path => (doc.Path, path.Line, Target: path.Path.TrimEnd('/'))))
                .Where(path => folders.Contains(path.Target.Split('/')[0]))
                .Where(path => !ObjectPaths.Contains(path.Target) && !LocalOnlyPaths.Any(path.Target.StartsWith))
                .Where(path => !suffixes.Contains(path.Target) && !suffixes.Contains(RemoveMember(path.Target)));
            AssertNone(
                missing.Select(path => $"{path.Path}:{path.Line} {path.Target}"),
                "資料に、もう無いファイルかフォルダが書かれています");
        }

        [Test]
        public void Links_Exist()
        {
            var missing = new List<string>();
            foreach (var doc in Docs())
            {
                string folder = Path.GetDirectoryName(Path.Combine(ProjectRoot, doc.Path));
                missing.AddRange(doc.Finder.Links()
                    .Where(link => !Exists(Path.Combine(folder, Uri.UnescapeDataString(link.Target))))
                    .Select(link => $"{doc.Path}:{link.Line} {link.Target}"));
                missing.AddRange(doc.Finder.Imports()
                    .Where(import => !Exists(Path.Combine(ProjectRoot, import.Path)))
                    .Select(import => $"{doc.Path}:{import.Line} @{import.Path}"));
            }
            AssertNone(missing, "資料のリンク先がありません");
        }

        // 直ったのに残った例外は、次に同じ名前の古い記述を見逃す
        [Test]
        public void Exceptions_AreStillUsed()
        {
            var finders = Docs().Select(doc => doc.Finder).ToList();
            var names = new HashSet<string>(finders.SelectMany(finder => finder.Names().Concat(finder.Namespaces())).Select(name => name.Name));
            var paths = new HashSet<string>(finders.SelectMany(finder => finder.Paths()).Select(path => path.Path.TrimEnd('/')));
            AssertNone(
                AllowedNames.Where(name => !names.Contains(name)).Concat(ObjectPaths.Where(path => !paths.Contains(path))),
                "もう資料に出てこない例外は消す");
        }

        [Test]
        public void Finder_PicksReferences()
        {
            var finder = new DocReferenceFinder(new[]
            {
                "The `OldPresenter` of `ToriStudio.Old.Views` calls `Window.Open()` in `Common/Foundation/Boot/`, see @docs/map-scene.md and [the page](a/b.md#c).",
                "`<Scene>ViewHolder` and `…Facade` are patterns, `Card` is a plain word, `_field` is a name.",
            });

            CollectionAssert.AreEqual(new[] { (1, "OldPresenter"), (1, "ToriStudio"), (2, "_field") }, finder.Names());
            CollectionAssert.AreEqual(new[] { (1, "ToriStudio.Old.Views") }, finder.Namespaces());
            CollectionAssert.IsSubsetOf(new[] { (1, "Window", "Open") }, finder.TypeMembers());
            CollectionAssert.AreEqual(new[] { (1, "Common/Foundation/Boot/") }, finder.Paths());
            CollectionAssert.AreEqual(new[] { (1, "a/b.md") }, finder.Links());
            CollectionAssert.AreEqual(new[] { (1, "docs/map-scene.md") }, finder.Imports());
        }

        [Test]
        public void Finder_SkipsOnlyWhatIsWrittenAsPast()
        {
            var finder = new DocReferenceFinder(new[]
            {
                "`NewName` does it (it is `OtherName`'s job (until 2026-12-10 `PastName` did it)). Until 2026-12-10 it was `PastName`. `LastName` ends it.",
                "- **History.** Until 2026-11-29 the boot was spread out:",
                "  - a `PastComponent`;",
                "- `ListName` is here now.",
                "| 2026-09-26 | `PastRow` | reason |",
                "```",
                "PastCode `PastCode`",
                "```",
            });

            CollectionAssert.AreEqual(
                new[] { (1, "NewName"), (1, "OtherName"), (1, "LastName"), (4, "ListName") },
                finder.Names());
        }

        private void AssertNone(IEnumerable<string> found, string message)
        {
            var list = found.Distinct().ToList();
            Assert.IsEmpty(list, message + "（いまの名前に直すか、過去のことだとわかる文にする）:\n" + string.Join("\n", list));
        }

        private IEnumerable<(string Path, DocReferenceFinder Finder)> Docs()
        {
            var files = new List<string> { "CLAUDE.md", "README.md", "Samples/Framework2DSample/README.md" };
            files.AddRange(Directory.GetFiles(Path.Combine(ProjectRoot, "docs"), "*.md", SearchOption.AllDirectories).Select(ToRelative));
            return files.Select(file => (file, new DocReferenceFinder(File.ReadAllLines(Path.Combine(ProjectRoot, file)))));
        }

        // 資料では、Inspector の項目（_blurBehind）を _ なしで書くこともある
        private bool IsKnown(HashSet<string> words, string name)
        {
            return words.Contains(name) || words.Contains("_" + name);
        }

        // コードに出てくる語と、シーン・プレハブの GameObject の名前、翻訳のキー、ファイルとフォルダの名前
        private HashSet<string> ReadProjectWords()
        {
            var words = new HashSet<string>();
            foreach (var path in ReadProjectPaths())
            {
                AddWords(words, Path.GetFileName(path.Path));
                if (path.IsFolder) continue;

                string file = Path.Combine(ProjectRoot, path.Path);
                switch (Path.GetExtension(file))
                {
                    case ".cs":
                        // コメントにだけ残った名前は、もう無い名前
                        AddWords(words, Regex.Replace(File.ReadAllText(file), "//.*", ""));
                        break;
                    case ".shader":
                    case ".asmdef":
                    case ".jslib":
                        AddWords(words, File.ReadAllText(file));
                        break;
                    case ".unity":
                    case ".prefab":
                    case ".asset":
                        AddObjectNames(words, file);
                        break;
                }
            }
            return words;
        }

        private void AddObjectNames(HashSet<string> words, string file)
        {
            // プレハブの実体が付け替えた名前は、次の行の value にある
            bool isOverriddenName = false;
            foreach (string line in File.ReadLines(file))
            {
                if (isOverriddenName || line.Contains("m_Name:") || line.Contains("m_Key:"))
                {
                    AddWords(words, line);
                }
                isOverriddenName = line.Contains("propertyPath: m_Name");
            }
        }

        private void AddWords(HashSet<string> words, string text)
        {
            foreach (Match match in Regex.Matches(text, @"\w+"))
            {
                words.Add(match.Value);
            }
        }

        private List<(string Path, bool IsFolder)> ReadProjectPaths()
        {
            var roots = new[] { "Assets", "docs", "ProjectSettings", "Samples/Framework2DSample/Assets" }
                .Concat(Directory.GetDirectories(Path.Combine(ProjectRoot, "Packages"), "com.toristudio.*").Select(ToRelative));
            var result = new List<(string Path, bool IsFolder)> { ("Packages/manifest.json", false), ("Packages", true) };
            foreach (string root in roots)
            {
                string full = Path.Combine(ProjectRoot, root);
                result.Add((root, true));
                result.AddRange(Directory.GetDirectories(full, "*", SearchOption.AllDirectories).Select(path => (ToRelative(path), true)));
                result.AddRange(Directory.GetFiles(full, "*", SearchOption.AllDirectories)
                    .Where(path => !path.EndsWith(".meta"))
                    .Select(path => (ToRelative(path), false)));
            }
            return result.Where(path => !path.Path.StartsWith("Assets/@Temp")).ToList();
        }

        // A.B.C なら A と A.B と A.B.C
        private IEnumerable<string> Prefixes(string name)
        {
            for (int end = name.IndexOf('.'); end >= 0; end = name.IndexOf('.', end + 1))
            {
                yield return name.Substring(0, end);
            }
            yield return name;
        }

        // 資料は途中のフォルダから書き、拡張子を省くこともある（Common/Foundation/Boot/GameBoot）
        private IEnumerable<string> Suffixes(string path)
        {
            string withoutExtension = Path.ChangeExtension(path, null);
            for (int start = 0; start >= 0; start = path.IndexOf('/', start) + 1)
            {
                yield return path.Substring(start);
                if (withoutExtension.Length > start) yield return withoutExtension.Substring(start);
                if (path.IndexOf('/', start) < 0) yield break;
            }
        }

        // Features/Battle/QueuedCardRunner.ExecuteNext のような、ファイルの後ろのメンバー
        private string RemoveMember(string path)
        {
            int dot = path.LastIndexOf('.');
            return dot > path.LastIndexOf('/') ? path.Substring(0, dot) : path;
        }

        // Unity やライブラリの名前。読み込み済みのものをすべて見るので、見つからなかった名前だけを調べる
        private HashSet<string> FindLoadedNames(IEnumerable<string> names)
        {
            var remaining = new HashSet<string>(names);
            var found = new HashSet<string>();
            foreach (var type in AppDomain.CurrentDomain.GetAssemblies().SelectMany(LoadTypes))
            {
                if (remaining.Count == 0) break;
                if (IsProjectType(type)) continue;

                foreach (string name in type.GetMembers(AllMembers | BindingFlags.DeclaredOnly).Select(member => member.Name).Append(SimpleName(type)))
                {
                    // 属性は Attribute を省いて書く
                    if (remaining.Remove(name)) found.Add(name);
                    string attribute = name.EndsWith("Attribute") ? name.Substring(0, name.Length - "Attribute".Length) : name;
                    if (remaining.Remove(attribute)) found.Add(attribute);
                }
            }
            return found;
        }

        private IEnumerable<Type> ProjectTypes()
        {
            return AppDomain.CurrentDomain.GetAssemblies().SelectMany(LoadTypes).Where(IsProjectType);
        }

        private bool IsProjectType(Type type)
        {
            return type.Namespace != null && type.Namespace.StartsWith("ToriStudio.");
        }

        private IEnumerable<Type> LoadTypes(Assembly assembly)
        {
            try
            {
                return assembly.GetTypes();
            }
            catch (ReflectionTypeLoadException exception)
            {
                return exception.Types.Where(type => type != null);
            }
        }

        private string SimpleName(Type type)
        {
            int arity = type.Name.IndexOf('`');
            return arity < 0 ? type.Name : type.Name.Substring(0, arity);
        }

        private bool HasMember(Type type, string member)
        {
            // 基底の private（[SerializeField] など）は FlattenHierarchy でも出ないので、たどって調べる
            for (var current = type; current != null; current = current.BaseType)
            {
                if (current.GetMember(member, AllMembers).Length > 0) return true;
            }
            return type.GetInterfaces().Any(contract => contract.GetMember(member, AllMembers).Length > 0);
        }

        private bool Exists(string path)
        {
            return File.Exists(path) || Directory.Exists(path);
        }

        private string ToRelative(string path)
        {
            return path.Replace('\\', '/').Substring(ProjectRoot.Length + 1);
        }
    }
}
