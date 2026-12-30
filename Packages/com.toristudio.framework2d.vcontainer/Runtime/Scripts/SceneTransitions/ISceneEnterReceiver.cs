using System;

namespace ToriStudio.Framework2D.VContainer
{
    /// <summary>
    /// シーンへ入る様子を、遷移（LifetimeScopeSceneEnterHook）へ知らせる先。遷移を通って組み上がったスコープにだけ登録される。
    /// Begin の後は Complete / Fail / Cancel のどれかを必ず1回呼ぶ: 呼ぶまで遷移の覆いは外れない。覆いが外れたら Begin で渡した onRevealed が呼ばれる
    /// </summary>
    public interface ISceneEnterReceiver
    {
        void Begin(Action onRevealed);

        void Complete();

        void Fail(Exception exception);

        void Cancel();
    }
}
