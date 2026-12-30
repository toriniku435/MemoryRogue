using UnityEngine;

namespace ToriStudio.MemoryRogue.Common.PackageImpl.WindowHosting
{
    /// <summary>
    /// バトルログの1行を、画面に出す形にしたもの。BattleLogFormatter が BattleLogEntry から作る。
    /// </summary>
    public readonly struct BattleLogLine
    {
        public string Text { get; }

        public BattleLogSide Side { get; }

        // 0: 行動・ターンの区切り、1: その結果、2: 結果に添える詳しい説明
        public int Indent { get; }

        // ターンの区切りでは null
        public Sprite Icon { get; }

        public BattleLogLine(string text, BattleLogSide side, int indent, Sprite icon)
        {
            Text = text;
            Side = side;
            Indent = indent;
            Icon = icon;
        }
    }

    /// <summary>
    /// 誰の行動か。View はこれで色を変える（味方・敵・ターンの区切り）。
    /// </summary>
    public enum BattleLogSide
    {
        Neutral,
        Player,
        Enemy,
    }
}
