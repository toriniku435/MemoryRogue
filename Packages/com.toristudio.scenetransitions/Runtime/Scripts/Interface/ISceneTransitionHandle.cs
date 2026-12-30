using System.Threading;
using Cysharp.Threading.Tasks;

namespace ToriStudio.SceneTransitions
{
    /// <summary>
    /// 遷移中に画面を覆う表示。ShowAsync で覆い（終わったときには前の画面が見えない）、覆っている間は毎フレーム SetProgress(0〜1)、HideAsync で外す。
    /// 遷移中の入力を止めるのもこの表示の役目。例外は遷移がログに出して先へ進む。
    /// </summary>
    public interface ISceneTransitionHandle
    {
        UniTask ShowAsync(CancellationToken token);
        void SetProgress(float progress);
        UniTask HideAsync(CancellationToken token);
    }
}
