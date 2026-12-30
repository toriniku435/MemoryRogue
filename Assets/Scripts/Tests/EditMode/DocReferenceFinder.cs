using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

namespace ToriStudio.MemoryRogue.Tests.EditMode
{
    /// <summary>
    /// 資料（Markdown）の1ファイルから、いまも実在するはずの参照を拾う: `` で囲んだ名前・型のメンバー・名前空間・パスと、リンク先。
    /// 過去のことだと書いてある文は拾わない。実在するかどうかは DocReferenceTests が調べる。
    /// </summary>
    internal sealed class DocReferenceFinder
    {
        // 過去のことだとわかる言い回し。ここに無い言い方で書かれた昔の名前は、古い記述として見つかる
        private static readonly Regex PastMarker = new Regex(
            @"\b(until (later )?(on )?20\d\d|until then|used to|it was|they were|there is no|an earlier|((was|were|are|been) |^\W*)(replaced|dropped|deleted|removed)|it replaced)\b|以前は|もとは",
            RegexOptions.IgnoreCase);
        private static readonly Regex DatedRow = new Regex(@"^\|\s*20\d\d-\d\d-\d\d\s*\|");
        private static readonly Regex InnermostParentheses = new Regex(@"\([^()]*\)");
        private static readonly Regex SentenceEnd = new Regex(@"(?<=[.!?。]\)?\*{0,2})\s+|(?<=。)");
        private static readonly Regex Code = new Regex(@"`([^`]+)`");
        private static readonly Regex Identifier = new Regex(@"(?<![\w>…〜*#])[A-Za-z_]\w*(?![\w…*])");
        private static readonly Regex Compound = new Regex(@"^(?!Xxx)(_[a-z]|\w*[a-z0-9][A-Z])\w*(?<!_)$");
        private static readonly Regex TypeMember = new Regex(@"(?<![\w.])([A-Z]\w+)(?:<[^<>]*>)?\.(?!(?:cs|asset|prefab|unity)\b)(_?[A-Za-z]\w*)");
        private static readonly Regex Namespace = new Regex(@"(?<![\w.])ToriStudio(?:\.\w+)+(?![\w<…*]|\.[<*…])");
        private static readonly Regex PlainPath = new Regex(@"^(?!.*\.\.)[\w@.\- ]+(/[\w@.\- ]+)*/?$");
        private static readonly Regex Link = new Regex(@"\]\(([^)\s#]+)(#[^)]*)?\)|(?:src|href)=""([^""#]+)""");
        private static readonly Regex Import = new Regex(@"@(docs/[\w\-/]+\.md)");

        private readonly List<(int Line, string Text)> _sentences;
        private readonly string[] _lines;

        public DocReferenceFinder(string[] lines)
        {
            _lines = lines;
            _sentences = PresentSentences(lines).ToList();
        }

        // 大文字の区切りか先頭の _ がある名前だけ。1語の名前（Card など）は普通の言葉と見分けられない。
        // …Facade・<Scene>ViewHolder・Xxx〜 のような名付けの型と、色（#E8FBFF）は名前ではないので拾わない
        public IEnumerable<(int Line, string Name)> Names()
        {
            return Codes()
                .Where(code => !code.Text.Contains("://"))
                .SelectMany(code => Identifier.Matches(code.Text).Cast<Match>().Select(match => (code.Line, match.Value)))
                .Where(name => name.Value.Length > 4 && Compound.IsMatch(name.Value));
        }

        public IEnumerable<(int Line, string Type, string Member)> TypeMembers()
        {
            return Codes().SelectMany(code => TypeMember.Matches(code.Text).Cast<Match>()
                .Select(match => (code.Line, match.Groups[1].Value, match.Groups[2].Value)));
        }

        // 名前空間のほか、アセンブリ名や完全修飾の型名も混ざる
        public IEnumerable<(int Line, string Name)> Namespaces()
        {
            return Codes().SelectMany(code => Namespace.Matches(code.Text).Cast<Match>().Select(match => (code.Line, match.Value)));
        }

        public IEnumerable<(int Line, string Path)> Paths()
        {
            return Codes().Where(code => code.Text.Contains('/') && PlainPath.IsMatch(code.Text));
        }

        // リンクは過去の文でも切れていてはいけないので、すべて拾う
        public IEnumerable<(int Line, string Target)> Links()
        {
            for (int i = 0; i < _lines.Length; i++)
            {
                foreach (Match match in Link.Matches(_lines[i]))
                {
                    string target = match.Groups[1].Success ? match.Groups[1].Value : match.Groups[3].Value;
                    if (!target.Contains(':')) yield return (i + 1, target);
                }
            }
        }

        public IEnumerable<(int Line, string Path)> Imports()
        {
            return _lines.SelectMany((line, i) => Import.Matches(line).Cast<Match>().Select(match => (i + 1, match.Groups[1].Value)));
        }

        private IEnumerable<(int Line, string Text)> Codes()
        {
            return _sentences.SelectMany(sentence => Code.Matches(sentence.Text).Cast<Match>()
                .Select(match => (sentence.Line, match.Groups[1].Value)));
        }

        private IEnumerable<(int Line, string Text)> PresentSentences(string[] lines)
        {
            // 「以前はこうだった:」に続く、字下げした箇条書き
            int? pastListIndent = null;
            bool isCodeBlock = false;
            for (int i = 0; i < lines.Length; i++)
            {
                string line = lines[i];
                if (line.TrimStart().StartsWith("```"))
                {
                    isCodeBlock = !isCodeBlock;
                    continue;
                }
                if (isCodeBlock || string.IsNullOrWhiteSpace(line) || DatedRow.IsMatch(line)) continue;

                int indent = line.Length - line.TrimStart().Length;
                if (pastListIndent.HasValue && indent > pastListIndent.Value) continue;

                pastListIndent = PastMarker.IsMatch(line) && line.TrimEnd().EndsWith(":") ? indent : (int?)null;
                foreach (string sentence in SentenceEnd.Split(RemovePastParentheses(line)))
                {
                    if (!PastMarker.IsMatch(Code.Replace(sentence, ""))) yield return (i + 1, sentence);
                }
            }
        }

        // 長い文の中の「（以前は〜）」だけを除く。文ごと除くと、いまのことを書いた残りまで調べなくなる
        private string RemovePastParentheses(string line)
        {
            var kept = new List<string>();
            while (true)
            {
                var match = InnermostParentheses.Match(line);
                if (!match.Success) break;

                // 残す括弧は、外側の括弧を先に見終わるまで印に置き換えておく
                string text = match.Value;
                for (int i = kept.Count - 1; i >= 0; i--)
                {
                    text = text.Replace(Placeholder(i), kept[i]);
                }
                string replacement = "";
                if (!PastMarker.IsMatch(Code.Replace(text, "")))
                {
                    replacement = Placeholder(kept.Count);
                    kept.Add(text);
                }
                line = line.Substring(0, match.Index) + replacement + line.Substring(match.Index + match.Length);
            }
            for (int i = kept.Count - 1; i >= 0; i--)
            {
                line = line.Replace(Placeholder(i), kept[i]);
            }
            return line;
        }

        private string Placeholder(int index)
        {
            return "\u0001" + index + "\u0002";
        }
    }
}
