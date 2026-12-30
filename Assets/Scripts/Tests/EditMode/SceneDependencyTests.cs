using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using NUnit.Framework;
using UnityEngine;

namespace ToriStudio.MemoryRogue.Tests.EditMode
{
    /// <summary>
    /// 依存の向き: シーン同士は互いを参照しない。Window はシーンもほかの Window も参照しない（シーンが Window を使う）。下の4つの層はどちらも参照しない。
    /// 層の間は Boot → PackageImpl → Features → Foundation の一方通行。Features の中では、決まりとデータが View / Presenter を参照しない。
    /// シーンをまたいで渡すもの（パラメータ・結果）は PackageImpl/SceneTransition/TransitionData に置く。
    /// using を1行足すだけで破れ、コンパイルは通ってしまうので、ソースの名前空間の参照をここで見張る
    /// </summary>
    public sealed class SceneDependencyTests
    {
        private const string WindowFolder = "Window";
        private static readonly string[] LayerFolders = { "Boot", "PackageImpl", "Features", "Foundation" };

        private static string ScriptsRoot => Path.GetFullPath(Path.Combine(Application.dataPath, "Scripts"));
        private static string ScenesRoot => Path.Combine(ScriptsRoot, "Scenes");
        private static string WindowRoot => Path.Combine(ScriptsRoot, WindowFolder);

        [Test]
        public void Scene_DoesNotReferenceAnotherScene()
        {
            var scenes = SceneNames().ToList();
            var violations = new List<string>();
            foreach (var scene in scenes)
            {
                var others = scenes.Where(s => s != scene).ToList();
                violations.AddRange(FindReferences(Path.Combine(ScenesRoot, scene), others));
            }
            Assert.IsEmpty(
                violations,
                "シーンが別のシーンを参照しています（渡すものは PackageImpl/SceneTransition/TransitionData へ）:\n" + string.Join(
                    "\n",
                    violations));
        }

        [Test]
        public void Window_DoesNotReferenceScene()
        {
            var violations = FindReferences(WindowRoot, SceneNames().ToList());
            Assert.IsEmpty(violations, "Window がシーンを参照しています:\n" + string.Join("\n", violations));
        }

        [Test]
        public void Window_DoesNotReferenceAnotherWindow()
        {
            var windows = WindowNames().ToList();
            var violations = new List<string>();
            foreach (var window in windows)
            {
                var others = windows.Where(w => w != window).Select(w => WindowFolder + "." + w).ToList();
                violations.AddRange(FindReferences(Path.Combine(WindowRoot, window), others));
            }
            Assert.IsEmpty(
                violations,
                "Window が別の Window を参照しています（共用する部品は Features へ）:\n" + string.Join("\n", violations));
        }

        [Test]
        public void Layers_DoNotReferenceSceneOrWindow()
        {
            var targets = SceneNames().Append(WindowFolder).ToList();
            var violations = LayerFolders.SelectMany(layer => FindReferences(Path.Combine(ScriptsRoot, layer), targets));
            Assert.IsEmpty(violations, "シーンか Window より下の層が、シーンか Window を参照しています:\n" + string.Join("\n", violations));
        }

        // 層の向きは一方通行: Boot（起動）→ PackageImpl（セーブや遷移データ）→ Features（決まり）→ Foundation（土台）。
        // 例外は無い。上の層を使いたくなったら、その型がどの層のものかを見直す。
        // 名前空間の親を共有していて、using なしでも PackageImpl.… と書けるので、省略した名前でも見る
        [TestCase("Foundation", "Features", "PackageImpl", "Boot")]
        [TestCase("Features", "PackageImpl", "Boot")]
        [TestCase("PackageImpl", "Boot")]
        [TestCase("Scenes", "Boot")]
        [TestCase("Window", "Boot")]
        public void Layers_DependInOneDirection(string folder, params string[] upperLayers)
        {
            var pattern = new Regex(
                @"(?<![\.\w])(?:ToriStudio\.MemoryRogue\.)?(" + string.Join("|", upperLayers) + @")\.\w+");
            var violations = new List<string>();
            string root = Path.Combine(ScriptsRoot, folder);
            foreach (string file in Directory.GetFiles(root, "*.cs", SearchOption.AllDirectories))
            {
                // このファイル自身の namespace の宣言は数えない
                string code = Regex.Replace(Strip(File.ReadAllText(file)), @"^\s*namespace [^\n]*", "", RegexOptions.Multiline);
                foreach (Match match in pattern.Matches(code))
                {
                    violations.Add(file.Substring(ScriptsRoot.Length + 1).Replace('\\', '/') + " -> " + match.Value);
                }
            }
            Assert.IsEmpty(
                violations.Distinct(),
                $"{folder} が上の層を参照しています:\n" + string.Join("\n", violations.Distinct()));
        }

        // 機能の決まりとデータは画面を知らない（画面なしで戦闘やランを進められるように）。
        // 名前空間が層を含まず using に出ないので、型名で見る。UnitVisualDefinition の仲間だけは、見た目を作るのが役目なので例外
        [Test]
        public void FeatureRules_DoNotReferenceViewsOrPresenters()
        {
            string root = Path.Combine(ScriptsRoot, "Features");
            var files = Directory.GetFiles(root, "*.cs", SearchOption.AllDirectories)
                .ToLookup(file => IsUnder(file, "Views") || IsUnder(file, "Presenters"));
            var displayTypes = files[true].SelectMany(file => DeclaredTypes(File.ReadAllText(file))).Distinct().ToList();
            Assert.IsNotEmpty(displayTypes, "Features の View と Presenter が見つかりません（フォルダの名前が変わった？）");

            var pattern = new Regex(
                @"(?<![\.\w])(" + string.Join("|", displayTypes.Select(Regex.Escape)) + @")\b"
                + @"|\bToriStudio\.MemoryRogue\.Foundation\.(Views|Presenters)\b");
            var violations = new List<string>();
            foreach (string file in files[false].Where(file => !IsUnder(file, "UnitVisuals")))
            {
                foreach (Match match in pattern.Matches(Strip(File.ReadAllText(file))))
                {
                    violations.Add(file.Substring(ScriptsRoot.Length + 1).Replace('\\', '/') + " -> " + match.Value);
                }
            }
            Assert.IsEmpty(
                violations.Distinct(),
                "Features の決まりやデータが View / Presenter を参照しています（値か通知で返し、表示側に読ませる）:\n" + string.Join(
                    "\n",
                    violations.Distinct()));
        }

        // 窓口（直下の …Facade）を持つサブ機能は、直下に置いた型（窓口・Context・View のまとまり・Scope が渡すデータ）だけが外への入口。
        // 中身は同じ名前空間で、同じアセンブリなので internal でも隠せず、using も見張りにならないため型名で見る
        [Test]
        public void SubFeature_IsReachedOnlyThroughItsTop()
        {
            var violations = new List<string>();
            var gameFiles = LayerFolders.Select(layer => Path.Combine(ScriptsRoot, layer)).Append(ScenesRoot).Append(WindowRoot)
                .SelectMany(root => Directory.GetFiles(root, "*.cs", SearchOption.AllDirectories)).ToList();
            var features = Directory.GetDirectories(ScenesRoot, "*", SearchOption.AllDirectories)
                .Where(dir => Directory.GetFiles(dir, "*Facade.cs").Length > 0);
            foreach (string feature in features)
            {
                var hidden = Directory.GetFiles(feature, "*.cs", SearchOption.AllDirectories)
                    .Where(file => Path.GetDirectoryName(file) != feature)
                    .SelectMany(file => DeclaredTypes(File.ReadAllText(file)))
                    .Distinct().ToList();
                if (hidden.Count == 0) continue;

                var pattern = new Regex(@"(?<![\.\w])(" + string.Join("|", hidden.Select(Regex.Escape)) + @")\b");
                foreach (var file in gameFiles.Where(file => !file.StartsWith(feature + Path.DirectorySeparatorChar)))
                {
                    foreach (Match match in pattern.Matches(Strip(File.ReadAllText(file))))
                    {
                        violations.Add(file.Substring(ScriptsRoot.Length + 1).Replace(
                            '\\',
                            '/') + " -> " + match.Value);
                    }
                }
            }
            Assert.IsEmpty(
                violations.Distinct(),
                "サブ機能の中身を外から参照しています（窓口を通す）:\n" + string.Join("\n", violations.Distinct()));
        }

        // シーンのサブ機能（Scope・Shared 以外の直下のフォルダ）は互いを知らない: 名指ししてよいのは 下の層・Shared・自分のフォルダの型だけ。
        // サブ機能どうしのやり取りは、Scope が窓口の Context と event でつなぐ
        [Test]
        public void SubFeatures_DoNotReferenceEachOther()
        {
            var violations = new List<string>();
            foreach (string scene in Directory.GetDirectories(ScenesRoot))
            {
                var modules = Directory.GetDirectories(scene)
                    .Where(dir => Path.GetFileName(dir) != "Scope" && Path.GetFileName(dir) != "Shared").ToList();
                // 窓口の無い小さなシーンは層で分けただけで、サブ機能ではない
                if (!modules.Any(dir => Directory.GetFiles(dir, "*Facade.cs").Length > 0)) continue;

                foreach (string module in modules)
                {
                    var own = Directory.GetFiles(module, "*.cs", SearchOption.AllDirectories);
                    var ownTypes = new HashSet<string>(own.SelectMany(file => DeclaredTypes(File.ReadAllText(file))));
                    string shared = Path.Combine(scene, "Shared");
                    var others = Directory.GetFiles(scene, "*.cs", SearchOption.AllDirectories)
                        .Where(file => !file.StartsWith(module + Path.DirectorySeparatorChar) && !file.StartsWith(shared + Path.DirectorySeparatorChar))
                        .SelectMany(file => DeclaredTypes(File.ReadAllText(file)))
                        .Where(type => !ownTypes.Contains(type))
                        .Distinct().ToList();
                    if (others.Count == 0) continue;

                    var pattern = new Regex(@"(?<![\.\w])(" + string.Join("|", others.Select(Regex.Escape)) + @")\b");
                    foreach (string file in own)
                    {
                        foreach (Match match in pattern.Matches(Strip(File.ReadAllText(file))))
                        {
                            violations.Add(file.Substring(ScriptsRoot.Length + 1).Replace(
                                '\\',
                                '/') + " -> " + match.Value);
                        }
                    }
                }
            }
            Assert.IsEmpty(
                violations.Distinct(),
                "サブ機能がほかのサブ機能を参照しています（Scope で Context と event につなぐ）:\n" + string.Join("\n", violations.Distinct()));
        }

        private bool IsUnder(string file, string folderName)
        {
            return file.Contains(Path.DirectorySeparatorChar + folderName + Path.DirectorySeparatorChar);
        }

        // Scenes/ 直下のシーンのフォルダ名 = 名前空間の2段目
        private IEnumerable<string> SceneNames()
        {
            return Directory.GetDirectories(ScenesRoot).Select(Path.GetFileName);
        }

        // Window/ 直下のウインドウのフォルダ名 = 名前空間の3段目
        private IEnumerable<string> WindowNames()
        {
            return Directory.GetDirectories(WindowRoot).Select(Path.GetFileName);
        }

        // ファイルの最上位（名前空間の直下）に宣言された型の名前。入れ子の型は含めない
        private IEnumerable<string> DeclaredTypes(string code)
        {
            var pattern = new Regex(
                @"^    (?:\w[\w ]* )?(?:class|struct|enum|interface)\s+(\w+)",
                RegexOptions.Multiline);
            return pattern.Matches(Strip(code)).Cast<Match>().Select(match => match.Groups[1].Value);
        }

        // folder 以下の .cs から、ToriStudio.MemoryRogue.<target> への参照（using・完全修飾名）を探す。コメントと文字列は除く
        private List<string> FindReferences(string folder, IReadOnlyCollection<string> targets)
        {
            var result = new List<string>();
            if (targets.Count == 0) return result;
            var pattern = new Regex(@"\bToriStudio\.MemoryRogue\.(" + string.Join(
                "|",
                targets.Select(Regex.Escape)) + @")\b");
            foreach (var file in Directory.GetFiles(folder, "*.cs", SearchOption.AllDirectories))
            {
                string code = Strip(File.ReadAllText(file));
                foreach (Match match in pattern.Matches(code))
                {
                    result.Add(file.Substring(ScriptsRoot.Length + 1).Replace('\\', '/') + " -> " + match.Value);
                }
            }
            return result.Distinct().ToList();
        }

        private string Strip(string code)
        {
            code = Regex.Replace(code, @"/\*.*?\*/", "", RegexOptions.Singleline);
            code = Regex.Replace(code, @"//[^\n]*", "");
            return Regex.Replace(code, "\"(?:[^\"\\\\\\n]|\\\\.)*\"", "\"\"");
        }
    }
}
