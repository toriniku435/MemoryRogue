using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using NUnit.Framework;
using UnityEngine;

namespace ToriStudio.MemoryRogue.Tests.EditMode
{
    /// <summary>
    /// Debug.Log がリリースビルドに残らないことを見張る: ゲームは GameLog.Info を使い、土台とパッケージは経過を書かない。
    /// エラー・警告・例外は見ない（リリースでも残す）。Editor・Tests と、#if で開発用に囲んだ所は自由。
    /// </summary>
    public sealed class LogUsageTests
    {
        private static readonly Regex InfoLog = new Regex(@"\bDebug\.(Log|LogFormat)\s*\(");
        private static readonly Regex DevelopmentOnly = new Regex(@"^#if\s+UNITY_EDITOR(\s*\|\|\s*DEVELOPMENT_BUILD)?\s*(//.*)?$");

        [Test]
        public void RuntimeCode_DoesNotCallDebugLog()
        {
            string projectRoot = Path.GetDirectoryName(Application.dataPath);
            var roots = new List<string>
            {
                Path.Combine(Application.dataPath, "Scripts"),
            };
            roots.AddRange(Directory.GetDirectories(Path.Combine(projectRoot, "Packages"), "com.toristudio.*"));

            var violations = new List<string>();
            foreach (string path in roots.SelectMany(root => Directory.GetFiles(root, "*.cs", SearchOption.AllDirectories)))
            {
                string relative = path.Substring(projectRoot.Length + 1).Replace('\\', '/');
                if (relative.Contains("/Editor/") || relative.Contains("/Tests/") || relative.EndsWith("/GameLog.cs")) continue;

                violations.AddRange(FindInfoLogs(File.ReadAllLines(path)).Select(line => $"{relative}:{line}"));
            }
            Assert.IsEmpty(violations, "Debug.Log がリリースビルドに残ります（ゲームなら GameLog.Info を使う）:\n" + string.Join("\n", violations));
        }

        [Test]
        public void FindInfoLogs_SkipsCommentsErrorsAndDevelopmentOnlyBlocks()
        {
            var lines = new[]
            {
                "Debug.Log(1);",
                "// Debug.Log(2);",
                "Debug.LogError(3);",
                "#if UNITY_EDITOR || DEVELOPMENT_BUILD",
                "#if UNITY_ANDROID",
                "Debug.Log(6);",
                "#endif",
                "Debug.Log(8);",
                "#else",
                "Debug.Log(10);",
                "#endif",
                "#if !UNITY_EDITOR",
                "UnityEngine.Debug.Log(13);",
                "#endif",
            };

            CollectionAssert.AreEqual(new[] { 1, 10, 13 }, FindInfoLogs(lines));
        }

        // 見つけた行の番号（1 始まり）
        private List<int> FindInfoLogs(string[] lines)
        {
            var result = new List<int>();
            var isDevelopmentOnly = new Stack<bool>();
            for (int i = 0; i < lines.Length; i++)
            {
                string line = lines[i].Trim();
                if (line.StartsWith("#if"))
                {
                    isDevelopmentOnly.Push(DevelopmentOnly.IsMatch(line));
                }
                else if (line.StartsWith("#else") || line.StartsWith("#elif"))
                {
                    isDevelopmentOnly.Pop();
                    isDevelopmentOnly.Push(false);
                }
                else if (line.StartsWith("#endif"))
                {
                    isDevelopmentOnly.Pop();
                }
                else if (!isDevelopmentOnly.Contains(true) && InfoLog.IsMatch(Regex.Replace(line, "//.*", "")))
                {
                    result.Add(i + 1);
                }
            }
            return result;
        }
    }
}
