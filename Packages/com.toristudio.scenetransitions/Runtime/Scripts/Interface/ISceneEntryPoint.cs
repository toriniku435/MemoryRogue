using System.Threading;
using Cysharp.Threading.Tasks;

namespace ToriStudio.SceneTransitions
{
    /// <summary>
    /// シーンの入口（既定の入り方 EntryPointSceneEnterHook が使う）。internal なので、作れるのは SceneEntryPoint&lt;TData&gt; の継承だけ。
    /// </summary>
    internal interface ISceneEntryPoint
    {
        // このデータで入れるか。null は受け取らない（どのシーンにもデータを持って入る）
        bool Accepts(SceneTransitionData data);

        // シーンを起動する。最初の await までは Start より前に走る。完了するまで遷移の覆いは外れない
        UniTask EnterAsync(SceneTransitionData data, CancellationToken token);

        // 覆いが外れて、画面が見えるようになった。
        // 見えてから動き出すもの（登場の演出、最初に開くウインドウ）は、ここから始める
        void OnRevealed();
    }
}
