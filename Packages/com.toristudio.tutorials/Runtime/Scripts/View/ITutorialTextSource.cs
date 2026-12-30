using System;

namespace ToriStudio.Tutorials
{
    /// <summary>
    /// チュートリアルの文言をゲームから引く口。手の文言のキーを文字列にし、スキップと「クリックで次へ」の文言を返す。
    /// 言語が変わったら Changed を知らせる（流している手を出し直す）。
    /// </summary>
    public interface ITutorialTextSource
    {
        event Action Changed;

        string SkipLabel { get; }

        string NextHint { get; }

        string GetStepText(TutorialStep step);
    }
}
