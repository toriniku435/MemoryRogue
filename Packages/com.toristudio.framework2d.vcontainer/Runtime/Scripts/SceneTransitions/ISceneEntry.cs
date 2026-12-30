using System.Threading;
using Cysharp.Threading.Tasks;

namespace ToriStudio.Framework2D.VContainer
{
    /// <summary>
    /// シーンの Entry。シーンのスコープに登録しておくと、シーンへの入り方（SceneEnterSequence）が引いて EnterAsync を待ち、覆いが外れたら OnRevealed を呼ぶ。
    /// EnterAsync が終わるまで遷移の覆いは外れない。投げた例外は遷移へ失敗として渡る
    /// </summary>
    public interface ISceneEntry
    {
        UniTask EnterAsync(CancellationToken token);

        void OnRevealed();
    }
}
