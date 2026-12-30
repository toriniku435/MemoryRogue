using System;
using R3;
using ToriStudio.WindowHosting;

namespace ToriStudio.MemoryRogue.Common.PackageImpl.WindowHosting
{
    /// <summary>
    /// 戦闘全体のログを開くときに渡す読み口。ログのモデルは渡さず、書いた行を読む Func と、増えた知らせだけを渡す
    /// （ウインドウがログを書き換えられないように。行の書き方は戦闘のもの）。開いている間に増えた行も追える。
    /// </summary>
    public sealed class BattleLogShowData : WindowShowData
    {
        public Func<int> GetCount { get; }

        // 呼んだときの言語で書く
        public Func<int, BattleLogLine> GetLine { get; }

        public Observable<Unit> Added { get; }

        public BattleLogShowData(Func<int> getCount, Func<int, BattleLogLine> getLine, Observable<Unit> added)
        {
            GetCount = getCount;
            GetLine = getLine;
            Added = added;
        }
    }
}
