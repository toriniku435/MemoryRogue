using System;
using System.Threading;
using Cysharp.Threading.Tasks;

namespace ToriStudio.MemoryRogue.BattleScene.Match
{
    /// <summary>
    /// 決着までの進行を、途中で打ち切れる形で走らせる（あきらめる・デバッグの強制決着）。走らせた後は決着済みになる。
    /// 進行の中身（番を交互に回すこと）は司令塔（Scope の BattleFlow）が渡し、打ち切られたあとのフェーズも司令塔が決める。
    /// </summary>
    public sealed class BattleRunUseCase
    {
        // ターンの途中でも打ち切れるようにしたもの
        private CancellationTokenSource _abortSource;

        public bool IsDecided { get; private set; }

        public bool IsSurrendered { get; private set; }

        private bool CanAbort => !IsDecided && _abortSource != null;

        // 打ち切られたら true
        public async UniTask<bool> RunAsync(Func<CancellationToken, UniTask> runTurns, CancellationToken ct)
        {
            _abortSource = CancellationTokenSource.CreateLinkedTokenSource(ct);
            try
            {
                await runTurns.Invoke(_abortSource.Token);
                return false;
            }
            catch (OperationCanceledException) when (_abortSource.IsCancellationRequested && !ct.IsCancellationRequested)
            {
                // 自分の打ち切りだけを受け止める。シーンを出るときの取り消しはそのまま伝える
                return true;
            }
            finally
            {
                IsDecided = true;
                _abortSource.Dispose();
                _abortSource = null;
            }
        }

        // HP には触れないので、ログに「倒れた」は出ない。
        // 打ち切ると決着の処理がその場で続くことがあるので、あきらめた印は打ち切る前に付ける
        public void Surrender()
        {
            if (!CanAbort) return;
            IsSurrendered = true;
            _abortSource.Cancel();
        }

        public void Abort()
        {
            if (!CanAbort) return;
            _abortSource.Cancel();
        }
    }
}
