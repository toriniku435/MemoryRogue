using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine.SceneManagement;

namespace ToriStudio.SceneTransitions
{
    /// <summary>
    /// 読み込んだシーンにどう入るかを、使う側が差し込むための口。遷移は BeginLoad → 読み込み（Awake）→ EnterAsync → 覆いを外す → OnRevealed の順に呼ぶ。
    /// 既定は EntryPointSceneEnterHook（シーンの SceneEntryPoint&lt;TData&gt; にデータを渡す）。DI コンテナなどを使う側は、ここで自分の仕組みにつなぐ
    /// </summary>
    public interface ISceneEnterHook
    {
        // 読み込みを始める直前に呼ぶ。返した IDisposable（null でよい）は、新しいシーンの Awake が済んだ後に破棄する。
        // 例外を投げたら読み込まず、覆いを外して元の画面に留まる
        IDisposable BeginLoad(SceneTransitionData data);

        // 新しいシーンを、見せてよい状態にする。完了するまで遷移の覆いは外さない。例外は遷移がログに出して先へ進む
        UniTask EnterAsync(Scene scene, SceneTransitionData data, CancellationToken token);

        // 覆いが外れて、画面が見えるようになった
        void OnRevealed(Scene scene);
    }
}
