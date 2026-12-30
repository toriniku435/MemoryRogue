using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using NUnit.Framework;
using UnityEngine;

namespace ToriStudio.MemoryRogue.Tests.EditMode
{
    /// <summary>
    /// ファイル先頭の using が、System・外部ライブラリ・自作パッケージ・ゲームの層（Boot・Features・Foundation・PackageImpl）・それ以外のゲームの順に、
    /// 空行を挟まず、まとまりごとにアルファベット順（序数順）で並んでいるかを確かめる。別名はその後、#if で囲んだものは最後。
    /// 未使用かどうかはソースの文字だけでは分からない（拡張メソッドの using がある）ので見ない。
    /// </summary>
    public sealed class UsingOrderTests
    {
        private static readonly Regex Directive = new Regex(@"^using\s+(?!var\b)(?!\()(?:static\s+)?[\w.]+(\s*=\s*[\w.<>, ]+)?\s*;\s*$");
        private static readonly Regex SharedLayer = new Regex(@"^ToriStudio\.MemoryRogue\.(Boot|Features|Foundation|PackageImpl)(\.|$)");
        private static readonly Regex Preprocessor = new Regex(@"^#(if|else|elif|endif)\b");

        [Test]
        public void UsingDirectives_AreGroupedAndInOrdinalOrder()
        {
            string projectRoot = Path.GetDirectoryName(Application.dataPath);
            var roots = new List<string>
            {
                Path.Combine(Application.dataPath, "Scripts"),
            };
            roots.AddRange(Directory.GetDirectories(Path.Combine(projectRoot, "Packages"), "com.toristudio.*"));

            var violations = new List<string>();
            foreach (var root in roots.Where(Directory.Exists))
            {
                foreach (var path in Directory.GetFiles(root, "*.cs", SearchOption.AllDirectories))
                {
                    var region = ReadRegion(File.ReadAllLines(path));
                    if (!region.SequenceEqual(Sorted(region)))
                    {
                        violations.Add(path.Substring(projectRoot.Length + 1).Replace('\\', '/'));
                    }
                }
            }

            Assert.IsEmpty(violations, "using がまとまりごと・アルファベット順になっていない:\n" + string.Join("\n", violations));
        }

        // 最初の using から、using・空行・#if の続く所まで（末尾の空行は除く）
        private List<string> ReadRegion(string[] lines)
        {
            int first = Array.FindIndex(lines, line => Directive.IsMatch(line));
            if (first < 0) return new List<string>();

            int end = first;
            int depth = 0;
            while (end < lines.Length && (Directive.IsMatch(lines[end]) || lines[end].Trim().Length == 0 || Preprocessor.IsMatch(lines[end])))
            {
                // 先頭の using より前で開いた #if を閉じる行は、using の並びに含めない
                string trimmed = lines[end].Trim();
                if (trimmed.StartsWith("#if")) depth++;
                else if (trimmed.StartsWith("#") && depth == 0) break;
                else if (trimmed.StartsWith("#endif")) depth--;
                end++;
            }
            while (end > first && lines[end - 1].Trim().Length == 0)
            {
                end--;
            }
            return lines.Skip(first).Take(end - first).Select(line => line.Trim()).ToList();
        }

        private int GroupOf(string line)
        {
            string name = Key(line);
            if (name == "System" || name.StartsWith("System.")) return 0;
            if (SharedLayer.IsMatch(name)) return 3;
            if (name.StartsWith("ToriStudio.MemoryRogue")) return 4;
            if (name.StartsWith("ToriStudio.")) return 2;
            return 1;
        }

        private List<string> Sorted(List<string> region)
        {
            var plain = new List<string>();
            var aliases = new List<string>();
            var guarded = new List<(string Head, List<string> Body)>();
            List<string> current = null;
            foreach (var line in region)
            {
                if (line.Length == 0) continue;
                if (line.StartsWith("#if"))
                {
                    current = new List<string>();
                    guarded.Add((line, current));
                    continue;
                }
                if (line.StartsWith("#"))
                {
                    current = null;
                    continue;
                }

                if (current != null)
                {
                    current.Add(line);
                }
                else if (line.Contains("="))
                {
                    aliases.Add(line);
                }
                else
                {
                    plain.Add(line);
                }
            }

            var result = new List<string>();
            foreach (var group in plain.GroupBy(GroupOf).OrderBy(group => group.Key))
            {
                result.AddRange(group.OrderBy(Key, StringComparer.Ordinal));
            }
            result.AddRange(aliases.OrderBy(Key, StringComparer.Ordinal));
            foreach (var (head, body) in guarded)
            {
                result.Add(head);
                result.AddRange(body.OrderBy(Key, StringComparer.Ordinal));
                result.Add("#endif");
            }
            return result;
        }

        private string Key(string line)
        {
            return line.Substring("using".Length).Trim().TrimEnd(';').Trim();
        }
    }
}
