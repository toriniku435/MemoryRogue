using System;
using UnityEngine;

namespace ToriStudio.Tutorials
{
    /// <summary>
    /// チュートリアルの画面。どう見せるか（暗くする・枠・吹き出しの置き方・演出）はゲームが決め、何を出すか・いつ進むかは知らない。
    /// 画面は1つで、流し終えても壊さずに使い回す。
    /// </summary>
    public interface ITutorialView
    {
        // クリックで進む手で、画面か吹き出しが押された
        event Action NextRequested;

        event Action SkipRequested;

        void SetLabels(string skip, string next);

        // target は毎フレーム引き直す（null なら強調しない）。clickToAdvance でなければ強調した部分だけ操作できる
        void ShowStep(
            Func<RectTransform> target,
            string text,
            TutorialBubbleSide side,
            bool clickToAdvance,
            string counter);

        void HideStep();

        // 流し終えたか、途中で片付けた
        void Clear();

        // スキップを確かめている間は引っ込めて、下の画面（確認ウインドウ）を触れるようにする
        void SetSuspended(bool suspended);
    }
}
