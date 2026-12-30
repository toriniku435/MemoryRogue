using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using VContainer;
using VContainer.Unity;
using ToriStudio.SceneTransitions;

namespace ToriStudio.Framework2D.VContainer
{
    /// <summary>
    /// シーンへの入り方。シーンのスコープが組み上がると VContainer が始め、入り終わるまで待って結果を遷移へ知らせる（ISceneEnterReceiver）。
    /// 知らせは StartAsync の try / catch の中で必ず1回送る（送らないと覆いが外れない）。例外は投げ直さず遷移へ渡す（ログは遷移の側で1回）。
    /// Entry（ISceneEntry）はコンストラクタで受けず、型を確かめた後に try の中で引く: 引くことはシーンを組み立てること（Presenter やモデルが作られる）で、
    /// コンストラクタで受けるとそれがスコープの Awake で try の外に走り、データ違いや組み立ての失敗が遷移に届かず覆いが外れなくなる
    /// </summary>
    public sealed class SceneEnterSequence<TData> : IAsyncStartable, IDisposable
        where TData : SceneTransitionData
    {
        private readonly IObjectResolver _resolver;
        private bool _isEntered;
        private bool _isDisposed;

        public SceneEnterSequence(IObjectResolver resolver)
        {
            _resolver = resolver;
        }

        public void Dispose()
        {
            _isDisposed = true;
        }

        public async UniTask StartAsync(CancellationToken cancellation)
        {
            if (!_resolver.TryResolve<ISceneEnterReceiver>(out var receiver)) return;

            receiver.Begin(OnRevealed);
            try
            {
                await EnterAsync(cancellation);
                receiver.Complete();
            }
            catch (OperationCanceledException)
            {
                receiver.Cancel();
            }
            catch (Exception exception)
            {
                receiver.Fail(exception);
            }
        }

        // Entry が入り終わった（作ったウインドウが揃うまでを含む）後、そのフレームの終わりまで待つ:
        // シーンの1回目の Canvas レイアウトを覆いの下で済ませてから見せるため
        private async UniTask EnterAsync(CancellationToken token)
        {
            var data = _resolver.Resolve<SceneTransitionData>();
            if (!(data is TData)) throw new InvalidOperationException($"このシーンは {typeof(TData).Name} で入る。{data.GetType().Name} は受け取れないので入らない");

            _isEntered = true;
            await _resolver.Resolve<ISceneEntry>().EnterAsync(token);
            await UniTask.Yield(PlayerLoopTiming.PostLateUpdate, token);
        }

        // 覆いが外れる前にシーンが破棄された（Play を止めたなど）か、入らなかったなら、何もしない
        private void OnRevealed()
        {
            if (_isDisposed || !_isEntered) return;
            _resolver.Resolve<ISceneEntry>().OnRevealed();
        }
    }
}
