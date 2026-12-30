using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;
using NUnit.Framework;
using UnityEngine;

namespace ToriStudio.MemoryRogue.Tests.EditMode
{
    /// <summary>
    /// テキストの文字列は CommonText.SetText で渡し、text に直接書かない。
    /// 書いてもコンパイルは通り、見た目も同じになるので、ソースの代入をここで見張る。
    /// エディタの画面（UI Toolkit・IMGUI）は CommonText を使わないので見ない
    /// </summary>
    public sealed class CommonTextUsageTests
    {
        private static readonly Regex TextAssignment = new Regex(@"\.text\s*=(?!=)");

        [Test]
        public void NoScriptAssignsTextDirectly()
        {
            var scriptsRoot = Path.Combine(Application.dataPath, "Scripts");
            var editorRoot = Path.Combine(scriptsRoot, "Editor") + Path.DirectorySeparatorChar;
            var violations = new List<string>();
            foreach (var path in Directory.GetFiles(scriptsRoot, "*.cs", SearchOption.AllDirectories))
            {
                if (Path.GetFileName(path) == "CommonText.cs") continue;
                if (path.StartsWith(editorRoot)) continue;

                var lines = File.ReadAllLines(path);
                for (int i = 0; i < lines.Length; i++)
                {
                    if (TextAssignment.IsMatch(lines[i]))
                    {
                        violations.Add($"{path.Substring(scriptsRoot.Length + 1)}:{i + 1}: {lines[i].Trim()}");
                    }
                }
            }

            Assert.IsEmpty(violations, "text に直接書いている（CommonText.SetText にする）:\n" + string.Join("\n", violations));
        }
    }
}
