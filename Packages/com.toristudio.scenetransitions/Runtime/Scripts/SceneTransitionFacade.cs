using System;
using System.Threading;

namespace ToriStudio.SceneTransitions
{
    /// <summary>
    /// シーン遷移の入口。LoadScene で画面を覆い、次のシーンを読み込んでそこに入り、覆いを外す。
    /// 遷移中の LoadScene はエラーにして無視する。Initialize の前は何もしない。
    /// どのシーンにもデータを持って入る。最初に開くシーン（起動のシーン）には入らないので、使う側はそこから LoadScene で最初の画面へ進む。
    /// 入り方は ISceneEnterHook で差し替えられ、省くと EntryPointSceneEnterHook。
    /// 作るのも持つのも使う側（ゲームなら DI のスコープ）。パッケージは static な入口を持たない
    /// </summary>
    public sealed class SceneTransitionFacade : IDisposable
    {
        private SceneTransitionService _service;
        private CancellationTokenSource _lifetime;

        public void Initialize(ISceneTransitionHandle handle, ISceneEnterHook hook = null)
        {
            Dispose();
            _lifetime = new CancellationTokenSource();
            _service = new SceneTransitionService(handle, hook ?? new EntryPointSceneEnterHook());
        }

        public void LoadScene(SceneTransitionData data)
        {
            if (_service == null) return;
            _service.LoadSceneAsync(data, _lifetime.Token);
        }

        public void Dispose()
        {
            if (_lifetime == null) return;
            _lifetime.Cancel();
            _lifetime.Dispose();
            _lifetime = null;
            _service = null;
        }
    }
}
